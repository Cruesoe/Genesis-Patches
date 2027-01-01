using System;
using Verse;

namespace GenesisPatches
{
    // Turns known, harmless errors and warnings from other mods into info lines; everything else passes through unchanged
    public static class KnownErrorFilter
    {
        // Each entry: every fragment must appear in the message and, when Caller is set, the call stack must contain it. Remove an entry once its mod is fixed.
        private static readonly (string[] Fragments, string? Caller)[] KnownErrors =
        {
            // RimMarket re-spaces the research tree at startup, before Research: Organized lays it out (261211)
            (new[] { "Couldn't relax research project coordinates apart" }, "RimMarket.Compat.ResearchNodePlacer"),
            // Nuff's Auto-Patcher ships a 1.6 Vehicle Framework add-on built against a newer core, so every vehicle it patches throws (261118)
            (new[] { "nuff.AutoPatcherCombatExtended.DefDataHolder.StartNewLogEntry" }, null),
            // Weapon Range Rebalance for Combat Extended expects a CE verb on the tesla blaster; Genesis Patches applies the ranges it skips (261211)
            (new[] { "[Weapon Range Rebalance for Combat Extended", "Gun_TeslaBlaster", "Failed to find a node with the given xpath" }, null),
            (new[] { "[Weapon Range Rebalance for Combat Extended]", "PatchOperationFindMod(Vanilla Furniture Expanded - Security) failed" }, null),
            // The Generic Ammo Experience replaces AmmoSet_ArtilleryShell in lists where nothing uses it (261228)
            (new[] { "[The Generic Ammo Experience for Combat Extended", "//li[text()=\"AmmoSet_ArtilleryShell\"]", "Failed to find a node with the given xpath" }, null),
            (new[] { "[The Generic Ammo Experience for Combat Extended]", "PatchOperationReplace(//li[text()=\"AmmoSet_ArtilleryShell\"]) failed" }, null),
        };

        // Set only while this call logs its info line, so a re-entered Log.Error passes through; reset in finally
        [ThreadStatic] private static bool inFilter;

        public static bool Prefix(string text)
        {
            if (inFilter || text == null) return true;
            var match = Match(text);
            if (match == null) return true;
            inFilter = true;
            try
            {
                Log.Message("[Genesis Patches] Known message hidden:" + LineWith(text, match[0]));
            }
            finally
            {
                inFilter = false;
            }
            return false;
        }

        private static string[]? Match(string text)
        {
            foreach (var (fragments, caller) in KnownErrors)
            {
                var all = true;
                foreach (var fragment in fragments)
                {
                    if (text.IndexOf(fragment, StringComparison.Ordinal) < 0) { all = false; break; }
                }
                if (all && (caller == null || Environment.StackTrace.IndexOf(caller, StringComparison.Ordinal) >= 0)) return fragments;
            }
            return null;
        }

        // The line of the message that contains the fragment (messages can start with a header line)
        private static string LineWith(string text, string fragment)
        {
            var at = text.IndexOf(fragment, StringComparison.Ordinal);
            var start = text.LastIndexOf('\n', at) + 1;
            var end = text.IndexOf('\n', at);
            return (end < 0 ? text.Substring(start) : text.Substring(start, end - start)).Trim();
        }
    }
}
