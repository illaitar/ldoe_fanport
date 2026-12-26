// PORTED_CLASS: Assets.Core.Game.UI.State.StateTypedImageInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateTypedImageInfo : StateImageInfo
    {
        [SerializeField]
        private Image.Type _type;

        // PORTED_RVA: 0x4805e38
        // PORTED_RVA: 0x4805e40
        public Image.Type Type
        {
            get => _type;
            set => _type = value;
        }

        // PORTED_RVA: 0x4805e48
        public override void Apply(Image target)
        {
            base.Apply(target);
            target.type = _type;
        }

        // PORTED_RVA: 0x4805e7c
        public override void Take(Image target)
        {
            base.Take(target);
            _type = target.type;
        }

        // PORTED_RVA: 0x4805eac
        public StateTypedImageInfo()
        {
        }
    }
}
