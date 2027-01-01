using System.Collections.Generic;
using UnityEngine;

namespace LdoeCustom.Overrides
{
    internal static class LegacyOverridesPipeline
    {
        public static void Apply(IDictionary<string, object> repositories)
        {
            TutorialAndTrophyOverrides.Apply(repositories);
            HomeAndPlayerOverrides.ApplyPlayerInit(repositories);
            HomeAndPlayerOverrides.ApplyHomeLocation(repositories);
            Dictionary<string, int> researchLevels = BlueprintOverrides.ApplyBlueprints(repositories);
            BlueprintOverrides.ApplyFurnitureViews(repositories, researchLevels);
            GlobalMapOverrides.Apply(repositories);
            EconomyTimerOverrides.Apply(repositories);
            Debug.Log("[LegacyOverridesPipeline] Applied Classic Legacy + Non-P2W overrides.");
        }
    }
}
