// PORTED_CLASS: Assets.Core.Game.UI.State.StateMeshMaterialListInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateMeshMaterialListInfo : StateInfo<StateMeshMaterialList>
    {
        [SerializeField]
        private Material _material;

        // PORTED_RVA: 0x4804fa0
        public override void Apply(StateMeshMaterialList target)
        {
            foreach (Renderer renderer in target.Renderers)
            {
                renderer.sharedMaterial = _material;
            }
        }

        // PORTED_RVA: 0x4805254
        public override void Take(StateMeshMaterialList target)
        {
        }

        // PORTED_RVA: 0x4805258
        public StateMeshMaterialListInfo()
        {
        }
    }
}
