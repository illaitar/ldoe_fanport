// PORTED_CLASS: Assets.Core.Game.UI.State.StateMeshInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateMeshInfo : StateInfo<MeshFilter>
    {
        [SerializeField]
        private Mesh _mesh;

        // PORTED_RVA: 0x4804c94
        public override void Apply(MeshFilter target)
        {
            target.sharedMesh = _mesh;
        }

        // PORTED_RVA: 0x4804cb4
        public override void Take(MeshFilter target)
        {
            _mesh = target.mesh;
        }

        // PORTED_RVA: 0x4804ce4
        public StateMeshInfo()
        {
        }
    }
}
