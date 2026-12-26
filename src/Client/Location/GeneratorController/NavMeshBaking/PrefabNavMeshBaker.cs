// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PrefabNavMeshBaker
using UnityEngine;

namespace Location.GeneratorController.NavMeshBaking
{
    [DisallowMultipleComponent]
    public sealed class PrefabNavMeshBaker : MonoBehaviour
    {
        private const int DefaultObstacleMask = 512;

        [SerializeField]
        private LayerMask obstacleMask = DefaultObstacleMask;

        [SerializeField]
        [HideInInspector]
        private PrefabNavMeshFootprintMode footprintMode;

        [SerializeField]
        [HideInInspector]
        private Vector2 manualFootprintCenter;

        [SerializeField]
        [HideInInspector]
        private Vector2 manualFootprintSize = new Vector2(16f, 16f);

        [SerializeField]
        [HideInInspector]
        private float footprintPadding;

        [SerializeField]
        [HideInInspector]
        private PrefabNavMeshStampData stampData = new PrefabNavMeshStampData();

        // PORTED_RVA: 0x559ff38
        public LayerMask ObstacleMask
        {
            get => obstacleMask;
        }

        // PORTED_RVA: 0x559ff40
        public PrefabNavMeshFootprintMode FootprintMode
        {
            get => footprintMode;
        }

        // PORTED_RVA: 0x559ff48
        public Vector2 ManualFootprintCenter
        {
            get => manualFootprintCenter;
        }

        // PORTED_RVA: 0x559ff50
        public Vector2 ManualFootprintSize
        {
            get => manualFootprintSize;
        }

        // PORTED_RVA: 0x559ff58
        public float FootprintPadding
        {
            get => footprintPadding;
        }

        // PORTED_RVA: 0x559ff60
        public PrefabNavMeshStampData StampData
        {
            get => stampData;
        }

        // PORTED_RVA: 0x55a0088
        public PrefabNavMeshBaker()
        {
        }

        // PORTED_RVA: 0x559ff68
        public void AssignStampData(PrefabNavMeshStampData data)
        {
            stampData = data ?? new PrefabNavMeshStampData();
        }
    }
}
