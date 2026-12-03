using RimWorld;
using Verse;

namespace ra2;

public class Verb_Chrono : Verb
{
    private void hitThing()
    {
        foreach (var ap in CasterPawn.apparel.WornApparel)
        {
            if (ap.def.defName != "ra2_Hat_Chrono")
            {
                continue;
            }

            var crg = ap.TryGetComp<Comp_RemovingGun>();
            crg.resolveHitBuilding(currentTarget.Thing);
            break;
        }
    }

    protected override bool TryCastShot()
    {
        if (currentTarget.HasThing && currentTarget.Thing.Map != caster.Map)
        {
            return false;
        }

        if (verbProps.stopBurstWithoutLos && !TryFindShootLineFromTo(caster.Position, currentTarget, out _))
        {
            return false;
        }

        var comp = EquipmentSource?.GetComp<CompChangeableProjectile>();
        comp?.Notify_ProjectileLaunched();

        SpawnBeam();
        hitThing();
        return true;
    }


    private void SpawnBeam()
    {
        if (ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("ChronoBeam")) is not ChronoBeam cb)
        {
            return;
        }

        cb.Setup(caster, currentTarget);
        GenSpawn.Spawn(cb, caster.Position.ToVector3().ToIntVec3(), caster.Map);
    }


    public override bool Available()
    {
        if (!base.Available())
        {
            return false;
        }

        if (!base.CasterIsPawn)
        {
            return true;
        }

        var casterPawn = base.CasterPawn;
        return casterPawn.Faction == Faction.OfPlayer || !casterPawn.mindState.MeleeThreatStillThreat ||
               !casterPawn.mindState.meleeThreat.Position.AdjacentTo8WayOrInside(casterPawn.Position);
    }
}