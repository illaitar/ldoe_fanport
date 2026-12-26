// PORTED_CLASS: Assets.LocationEditor.Scripts.CombinedObject
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.LocationEditor.Scripts
{
    [Serializable]
    public class CombinedObject
    {
        public GameObject GameObject;
        public Mesh Mesh;
        public bool IfRoof;
        public List<int> CoordsKeys;

        // PORTED_RVA: 0x53d1b38
        public CombinedObject()
        {
            CoordsKeys = new List<int>();
        }
    }
}
