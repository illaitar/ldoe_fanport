// PORTED_CLASS: LocalPackages.Producer.Tasks.LogBuildContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public static class LogBuildContext
    {
        // PORTED_RVA: 0x479bbb0
        public static Func<bool> IsDebugBuild = () => Debug.isDebugBuild;

        // PORTED_RVA: 0x479baa0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            IsDebugBuild = () => Debug.isDebugBuild;
        }
    }
}
