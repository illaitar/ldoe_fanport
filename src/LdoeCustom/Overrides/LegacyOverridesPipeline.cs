using System.Collections.Generic;
using LdoeCustom.Hooks;
using UnityEngine;

namespace LdoeCustom.Overrides
{
    public static class LegacyOverridesPipeline
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void RegisterHooks()
        {
            LegacyOverridesHook.ApplyOverrides = Apply;
        }

        public static void Apply(IDictionary<string, object> repositories)
        {
            TutorialAndTrophyOverrides.Apply(repositories);
            HomeAndPlayerOverrides.ApplyPlayerInit(repositories);
            HomeAndPlayerOverrides.ApplyHomeLocation(repositories);
            Dictionary<string, int> researchLevels = BlueprintOverrides.ApplyBlueprints(repositories);
            BlueprintOverrides.ApplyFurnitureViews(repositories, researchLevels);
            GlobalMapOverrides.Apply(repositories);
            EconomyTimerOverrides.Apply(repositories);
            Debug.Log("[LegacyOverridesPipeline] Applied Classic Legacy + Non-P2W overrides (LdoeCustom.dll).");
        }
    }
}
