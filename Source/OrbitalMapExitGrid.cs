using HarmonyLib;
using RimWorld;
using Verse;

namespace GenesisPatches
{
    // Just Leave Already opens the map edge at home maps and sites without checking for orbit, where nobody can walk off the map
    public static class OrbitalMapExitGrid
    {
        public static void Apply(Harmony harmony)
        {
            if (AccessTools.TypeByName("LeaveTheMap.LeaveTheMapMod") == null)
            {
                return;
            }
            harmony.Patch(
                AccessTools.PropertyGetter(typeof(ExitMapGrid), nameof(ExitMapGrid.MapUsesExitGrid)),
                postfix: new HarmonyMethod(typeof(OrbitalMapExitGrid), nameof(Postfix)));
        }

        // Runs last so it has the final say over Just Leave Already's own postfix
        [HarmonyPriority(Priority.Last)]
        public static void Postfix(Map ___map, ref bool __result)
        {
            // Without Odyssey there is no orbit layer and Orbit is null, which never matches
            if (__result && ___map.Tile.LayerDef == PlanetLayerDefOf.Orbit)
            {
                __result = false;
            }
        }
    }
}
