using System;
using System.Collections.Generic;
using static LdoeCustom.Overrides.ReferenceDictHelpers;

namespace LdoeCustom.Overrides
{
    internal static class TutorialAndTrophyOverrides
    {
        public static void Apply(IDictionary<string, object> repositories)
        {
            Dictionary<string, object> chains = MaterializeSection(repositories, "trophy_road_chains");
            if (chains != null)
            {
                foreach (object chainObj in chains.Values)
                {
                    if (chainObj is Dictionary<string, object> chainDict)
                    {
                        chainDict["chapters"] = new List<object>();
                    }
                }
            }

            Dictionary<string, object> tr = MaterializeSection(repositories, "trophy_road");
            if (tr != null)
            {
                tr["stay_home_requirement"] = MakeDict("type", "false");
            }

            Dictionary<string, object> tutorials = MaterializeSection(repositories, "tutorial_scenario");
            if (tutorials != null)
            {
                List<string> removeKeys = new List<string>();
                foreach (string k in tutorials.Keys)
                {
                    if (k.StartsWith("tutor_ch_", StringComparison.Ordinal)
                        || k.IndexOf("trophy_road", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        removeKeys.Add(k);
                    }
                }
                for (int i = 0; i < removeKeys.Count; i++)
                {
                    tutorials.Remove(removeKeys[i]);
                }
            }
        }
    }
}
