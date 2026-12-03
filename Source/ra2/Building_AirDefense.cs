using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;
using Random = System.Random;

namespace ra2;

public class Building_AirDefense : Building
{
    private static readonly SoundDef dropPod_Open = SoundDef.Named("DropPod_Open");

    private readonly List<IntVec3> airCells = [];

    private readonly StunHandler stunner;
    private readonly int ticksAirInterval = 120;


    private readonly TurretTop_CustomSize top;

    private List<Thing> airThings = [];

    public LocalTargetInfo nowTarget;

    private int ticks;

    public Building_AirDefense()
    {
        top = new TurretTop_CustomSize(this);
        stunner = new StunHandler(this);
        nowTarget = null;
    }

    private IEnumerable<IntVec3> AirCells => AirCellsAround(Position, Map);

    private bool ShouldAttackNow
    {
        get
        {
            if (!Spawned)
            {
                return false;
            }

            if (!FlickUtility.WantsToBeOn(this))
            {
                return false;
            }

            if (underRoof)
            {
                return false;
            }

            var compPowerTrader = this.TryGetComp<CompPowerTrader>();
            if (compPowerTrader is { PowerOn: false })
            {
                return false;
            }

            if (stunner.Stunned)
            {
                return false;
            }

            var compRefuelable = this.TryGetComp<CompRefuelable>();
            return compRefuelable == null || compRefuelable.HasFuel;
        }
    }

    private static int range => 20;
    private bool underRoof => Position.Roofed(Map);


    public CompTurretTopSize TopSizeComp { get; private set; }

    public override string GetInspectString()
    {
        var sb = new StringBuilder();

        sb.Append(base.GetInspectString());

        if (underRoof)
        {
            sb.Append("\n" + "ADAUnderRoof".Translate());
        }


        return sb.ToString();
    }

    protected override void Tick()
    {
        base.Tick();
        doTurretTick();
        var compPowerTrader = this.TryGetComp<CompPowerTrader>();
        if (compPowerTrader is { PowerOn: true })
        {
            ticks++;
        }

        if (ticks < ticksAirInterval)
        {
            return;
        }

        if (ShouldAttackNow)
        {
            airThings = AirThings(AirCells);
            if (airThings.Count > 0)
            {
                var t = airThings.RandomElement();


                turnAndAttack(t);
            }
        }

        ticks = 0;
    }

    private List<Thing> AirThings(IEnumerable<IntVec3> intVecs)
    {
        var list = new List<Thing>();
        list.Clear();
        foreach (var intVec in intVecs)
        {
            if (intVec.InBounds(Map))
            {
                continue;
            }

            foreach (var thing in Map.thingGrid.ThingsListAt(intVec)
                         .Where(x => x != null))
            {
                if (thing is Building || thing.def.altitudeLayer == AltitudeLayer.Item || thing is Filth ||
                    thing is Mote || thing is Pawn || thing is Plant)
                {
                    continue;
                }

                if (IsAirTarget(thing))
                {
                    list.Add(thing);
                }
            }
        }

        return list;
    }


    private List<IntVec3> AirCellsAround(IntVec3 pos, Map map)
    {
        airCells.Clear();

        var num = GenRadial.NumCellsInRadius(range);
        for (var i = 0; i < num; i++)
        {
            var newCell = pos + GenRadial.RadialPattern[i];
            if (newCell.InBounds(map))
            {
                airCells.Add(newCell);
            }
        }


        return airCells;
    }


    private void turnAndAttack(Thing t)
    {
        if (!IsAirTarget(t))
        {
            return;
        }

        nowTarget = t;
        doTurretTick();
        var sd = DefDatabase<SoundDef>.GetNamed(TopSizeComp.Props.soundShoot);
        sd.PlayOneShot(new TargetInfo(Position, Map, true));
        FleckMaker.ThrowExplosionCell(Position, Map, FleckDefOf.ExplosionFlash, new Color(1, 1, 1));

        MoteMaker.ThrowText(DrawPos, Map, "AirDefenseHit".Translate(), new Color(0.66f, 0.66f, 0.12f));
        if (t is Projectile)
        {
            FleckMaker.ThrowSmoke(t.DrawPos, Map, 3f);
        }

        if (isPlayerInside(t) != null)
        {
            var builder = new StringBuilder();
            var text = "BeshotdownMsg".Translate(Faction.def.fixedName);

            builder.AppendLine(text);

            var pl = isPlayerInside(t);
            if (pl.Count > 0)
            {
                foreach (var p in pl)
                {
                    builder.AppendLine($"    -{p.Name}");
                }

                Find.LetterStack.ReceiveLetter("Beshotdown".Translate(), builder.ToString(), LetterDefOf.Death,
                    this);
            }
        }

        destoryAir(t);
        nowTarget = null;
    }

    private void destoryAir(Thing t)
    {
        if (t is DropPodIncoming dp)
        {
            var leftthing = new List<Thing>();
            for (var i = dp.Contents.innerContainer.Count - 1; i >= 0; i--)
            {
                var thing = dp.Contents.innerContainer[i];
                if (thing is Pawn p)
                {
                    p.Kill(null);
                    leftthing.Add(p);
                }
                else
                {
                    leftthing.Add(thing);
                }
            }


            var rr = new Random();
            foreach (var tt in leftthing)
            {
                if (tt is not Pawn)
                {
                    var v = rr.Next(100);
                    if (v >= Settings.droppodCargoDropPercentage)
                    {
                        continue;
                    }
                }


                GenPlace.TryPlaceThing(tt, dp.Position, Map, ThingPlaceMode.Near);


                dropPod_Open.PlayOneShot(new TargetInfo(tt));
            }

            for (var i = 0; i < 3; i++)
            {
                var sl = ThingMaker.MakeThing(ThingDefOf.ChunkSlagSteel);
                GenPlace.TryPlaceThing(sl, dp.Position, Map, ThingPlaceMode.Near);
            }
        }

        t.Destroy();
    }


    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ticks, "ticks");
    }


    private bool IsAirTarget(Thing t)
    {
        switch (t)
        {
            case Projectile p1:
            {
                var airbullet = p1.def.projectile.flyOverhead;

                if (!airbullet)
                {
                    return false;
                }

                foreach (var pe in BulletStore.theBullet)
                {
                    if (pe.shell != p1)
                    {
                        continue;
                    }

                    if (pe.launcher == null)
                    {
                        continue;
                    }

                    if (pe.launcher.Faction != Faction && pe.launcher.Faction.HostileTo(Faction))
                    {
                        return true;
                    }
                }

                break;
            }
            case DropPodIncoming dp:
            {
                for (var i = dp.Contents.innerContainer.Count - 1; i >= 0; i--)
                {
                    var thing = dp.Contents.innerContainer[i];
                    if (thing is not Pawn pawn)
                    {
                        continue;
                    }

                    if (pawn.Faction != Faction && pawn.Faction.HostileTo(Faction))
                    {
                        return true;
                    }
                }

                break;
            }
        }


        return false;
    }


    private List<Pawn> isPlayerInside(Thing t)
    {
        var result = new List<Pawn>();
        if (t is not DropPodIncoming dp)
        {
            return result;
        }

        for (var i = dp.Contents.innerContainer.Count - 1; i >= 0; i--)
        {
            var thing = dp.Contents.innerContainer[i];
            if (thing is not Pawn pawn)
            {
                continue;
            }

            if (pawn.Faction != Faction && pawn.Faction.HostileTo(Faction) && pawn.Faction == Faction.OfPlayer)
            {
                result.Add(pawn);
            }
        }

        return result;
    }


    private void doTurretTick()
    {
        var powerComp = this.TryGetComp<CompPowerTrader>();
        if ((powerComp == null || powerComp.PowerOn) && Spawned)
        {
            top.TurretTopTick();
        }
    }

    protected override void DrawAt(Vector3 drawLoc, bool flip = false)
    {
        top.DrawTurret();
        Comps_PostDraw();
    }

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        TopSizeComp = GetComp<CompTurretTopSize>();
    }
}