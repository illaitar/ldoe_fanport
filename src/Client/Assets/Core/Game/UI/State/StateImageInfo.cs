// PORTED_CLASS: Assets.Core.Game.UI.State.StateImageInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateImageInfo : StateGraphicInfoBase<Image>
    {
        [SerializeField]
        private Sprite _sprite;

        [SerializeField]
        private bool _preserveAspect;

        [SerializeField]
        private bool _fillCenter;

        // PORTED_RVA: 0x4801198
        // PORTED_RVA: 0x48011a0
        public Sprite Sprite
        {
            get => _sprite;
            set => _sprite = value;
        }

        // PORTED_RVA: 0x48011a8
        // PORTED_RVA: 0x48011b0
        public bool PreserveAspect
        {
            get => _preserveAspect;
            set => _preserveAspect = value;
        }

        // PORTED_RVA: 0x48011b8
        // PORTED_RVA: 0x48011c0
        public bool FillCenter
        {
            get => _fillCenter;
            set => _fillCenter = value;
        }

        // PORTED_RVA: 0x48011c8
        public override void Apply(Image target)
        {
            base.Apply(target);
            target.sprite = _sprite;
            target.preserveAspect = _preserveAspect;
            target.fillCenter = _fillCenter;
        }

        // PORTED_RVA: 0x4801258
        public override void Take(Image target)
        {
            base.Take(target);
            _sprite = target.sprite;
            _preserveAspect = target.preserveAspect;
            _fillCenter = target.fillCenter;
        }

        // PORTED_RVA: 0x48012d4
        public StateImageInfo()
        {
        }
    }
}
