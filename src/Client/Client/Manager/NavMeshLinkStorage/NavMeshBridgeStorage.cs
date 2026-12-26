// PORTED_CLASS: Client.Manager.NavMeshLinkStorage.NavMeshBridgeStorage
using System.Collections.Generic;
using UnityEngine;

namespace Client.Manager.NavMeshLinkStorage
{
    public static class NavMeshBridgeStorage
    {
        // PORTED_RVA: 0x4ea6b78
        private static readonly HashSet<NavMeshBridgeObject> _bridges = new HashSet<NavMeshBridgeObject>();

        // PORTED_RVA: 0x4ea66a0
        public static void Register(NavMeshBridgeObject navMeshBridgeObject)
        {
            _bridges.Add(navMeshBridgeObject);
        }

        // PORTED_RVA: 0x4ea6774
        public static void UnRegister(NavMeshBridgeObject navMeshBridgeObject)
        {
            _bridges.Remove(navMeshBridgeObject);
        }

        // PORTED_RVA: 0x4ea695c
        public static bool IsPointCloseToBridge(Vector3 point, float tolerance = 0.1f)
        {
            foreach (NavMeshBridgeObject bridge in _bridges)
            {
                if ((point - bridge.Center).sqrMagnitude <= bridge.SqrRadius + tolerance)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ea6b00
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _bridges.Clear();
        }
    }
}
