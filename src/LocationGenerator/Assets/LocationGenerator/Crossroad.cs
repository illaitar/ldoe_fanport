// PORTED_CLASS: Assets.LocationGenerator.Crossroad
using System;
using UnityEngine;

namespace Assets.LocationGenerator
{
    [Serializable]
    public struct Crossroad
    {
        // PORTED_RVA: 0x8c9dde8
        // PORTED_RVA: 0x8c9ddf0
        [field: SerializeField]
        public GameObject Prefab { get; private set; }

        // PORTED_RVA: 0x8c9ddf8
        // PORTED_RVA: 0x8c9de00
        [field: SerializeField]
        public string SurfaceMaskAddresable { get; private set; }

        // PORTED_RVA: 0x8c9de08
        // PORTED_RVA: 0x8c9de10
        [field: SerializeField]
        public float Rotation { get; private set; }

        // PORTED_RVA: 0x8c9de18
        // PORTED_RVA: 0x8c9de20
        [field: SerializeField]
        public Vector2 Size { get; private set; }
    }
}
