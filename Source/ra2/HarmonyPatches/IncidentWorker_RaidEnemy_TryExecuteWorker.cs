using HarmonyLib;
using RimWorld;

namespace ra2;

[HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "TryExecuteWorker", typeof(IncidentParms))]
public static class IncidentWorker_RaidEnemy_TryExecuteWorker
{
    public static void Postfix(IncidentParms parms)
    {
        IncidentWorker_Ra2RaidEnemy.TryExecuteWorker(parms);
    }
}