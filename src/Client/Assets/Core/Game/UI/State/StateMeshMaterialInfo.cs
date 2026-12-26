// PORTED_CLASS: Assets.Core.Game.UI.State.StateMeshMaterialInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateMeshMaterialInfo : StateInfo<Renderer>
    {
        [SerializeField]
        private Material _material;

        // PORTED_RVA: 0x4804d74
        public override void Apply(Renderer target)
        {
            target.sharedMaterial = _material;
        }

        // PORTED_RVA: 0x4804d94
        public override void Take(Renderer target)
        {
            _material = target.material;
        }

        // PORTED_RVA: 0x4804dc4
        public StateMeshMaterialInfo()
        {
        }
    }
}
