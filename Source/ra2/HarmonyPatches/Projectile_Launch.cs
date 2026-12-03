using HarmonyLib;
using UnityEngine;
using Verse;

namespace ra2;

[HarmonyPatch(typeof(Projectile), nameof(Projectile.Launch), typeof(Thing), typeof(Vector3), typeof(LocalTargetInfo),
    typeof(LocalTargetInfo), typeof(ProjectileHitFlags), typeof(bool), typeof(Thing), typeof(ThingDef))]
public static class Projectile_Launch
{
    public static void Postfix(Projectile __instance, Thing ___launcher)
    {
        if (__instance.def.projectile is not { flyOverhead: true })
        {
            return;
        }

        var PE = new ProjectileEnd(__instance, ___launcher);
        if (!BulletStore.theBullet.Contains(PE))
        {
            BulletStore.theBullet.Add(PE);
        }
    }
}