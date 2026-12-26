// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeySpawnPointRegistry
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public static class EasterTurkeySpawnPointRegistry
    {
        private static readonly Dictionary<EasterTurkeyWorkbench, Transform> SpawnPoints = new Dictionary<EasterTurkeyWorkbench, Transform>();

        // PORTED_RVA: 0x4868af0
        public static void Register(EasterTurkeyWorkbench workbench, EasterTurkeyStructureContainer container)
        {
            if (workbench == null || container == null)
            {
                return;
            }

            Transform spawnPoint = container.GetSpawnTransformOrDefault();
            if (spawnPoint != null)
            {
                SpawnPoints[workbench] = spawnPoint;
            }
        }

        // PORTED_RVA: 0x4868c78
        public static void Unregister(EasterTurkeyWorkbench workbench)
        {
            if (workbench != null)
            {
                SpawnPoints.Remove(workbench);
            }
        }

        // PORTED_RVA: 0x4868d08
        public static bool TryGetSpawnPoint(EasterTurkeyWorkbench workbench, out Transform spawnPoint)
        {
            if (workbench != null && SpawnPoints.TryGetValue(workbench, out spawnPoint) && spawnPoint != null)
            {
                return true;
            }

            spawnPoint = null;
            return false;
        }

        // PORTED_RVA: 0x4868df4
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SpawnPoints.Clear();
        }
    }
}
