// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialPropertyBlockInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateMaterialPropertyBlockInfo : StateInfo<MeshRenderer>
    {
        private static readonly int ZTest;
        private static readonly int ZWrite;

        [SerializeField]
        private float _zTest;

        [SerializeField]
        private int _renderQueue;

        [SerializeField]
        private float _zWrite;

        // PORTED_RVA: 0x4802a4c
        static StateMaterialPropertyBlockInfo()
        {
            ZTest = Shader.PropertyToID("_ZTest");
            ZWrite = Shader.PropertyToID("_ZWrite");
        }

        // PORTED_RVA: 0x4802850
        public override void Apply(MeshRenderer target)
        {
            target.material.renderQueue = _renderQueue;
            target.material.SetFloat(ZTest, _zTest);
            target.material.SetFloat(ZWrite, _zWrite);
        }

        // PORTED_RVA: 0x4802928
        public override void Take(MeshRenderer target)
        {
            _renderQueue = target.sharedMaterial.renderQueue;
            _zTest = target.sharedMaterial.GetFloat(ZTest);
            _zWrite = target.sharedMaterial.GetFloat(ZWrite);
        }

        // PORTED_RVA: 0x4802a04
        public StateMaterialPropertyBlockInfo()
        {
        }
    }
}
