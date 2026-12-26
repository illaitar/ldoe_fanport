// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialColorAlphaInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public sealed class StateMaterialColorAlphaInfo : StateInfo<MeshRenderer>
    {
        [SerializeField]
        private string _colorNameId;

        [SerializeField]
        [Range(0f, 1f)]
        private float _alpha;

        // PORTED_RVA: 0x48026b0
        public override void Apply(MeshRenderer target)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            Color color = target.sharedMaterial.GetColor(_colorNameId);
            color.a = _alpha;
            block.SetColor(_colorNameId, color);
            target.SetPropertyBlock(block);
        }

        // PORTED_RVA: 0x4802758
        public override void Take(MeshRenderer target)
        {
        }

        // PORTED_RVA: 0x480275c
        public StateMaterialColorAlphaInfo()
        {
        }
    }
}
