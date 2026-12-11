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
            // Better Architect Menu gates its Vehicle Map Framework folder with IfModActiveAny, which RimWorld ignores (261116)
            (new[] { "Better Architect Menu", "DesignationCategoryDef", "VMF_VehicleMap" }, null),
            // TD Find Lib - Continued looks for a Float Sub-Menus compatibility assembly that it doesn't ship (261115)
            (new[] { "Float Sub-Menu is installed, but TD Compatibility for it isn't" }, null),
            // Nuff's Auto-Patcher ships a 1.6 Vehicle Framework add-on built against a newer core, so every vehicle it patches throws (261118)
            (new[] { "nuff.AutoPatcherCombatExtended.DefDataHolder.StartNewLogEntry" }, null),
            // RimMarket re-spaces the research tree at startup, before Research: Organized lays it out (261211)
            (new[] { "Couldn't relax research project coordinates apart" }, "RimMarket.Compat.ResearchNodePlacer"),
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
