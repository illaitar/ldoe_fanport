// PORTED_CLASS: Assets.Core.Game.UI.State.StateLayoutElementInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateLayoutElementInfo : StateBehaviourInfoBase<LayoutElement>
    {
        [SerializeField]
        private float _minWidth;

        [SerializeField]
        private float _minHeight;

        [SerializeField]
        private float _preferredWidth;

        [SerializeField]
        private float _preferredHeight;

        [SerializeField]
        private float _flexibleWidth;

        [SerializeField]
        private float _flexibleHeight;

        // PORTED_RVA: 0x4801520
        // PORTED_RVA: 0x4801528
        public float MinWidth
        {
            get => _minWidth;
            set => _minWidth = value;
        }

        // PORTED_RVA: 0x4801530
        // PORTED_RVA: 0x4801538
        public float MinHeight
        {
            get => _minHeight;
            set => _minHeight = value;
        }

        // PORTED_RVA: 0x4801540
        // PORTED_RVA: 0x4801548
        public float PreferredWidth
        {
            get => _preferredWidth;
            set => _preferredWidth = value;
        }

        // PORTED_RVA: 0x4801550
        // PORTED_RVA: 0x4801558
        public float PreferredHeight
        {
            get => _preferredHeight;
            set => _preferredHeight = value;
        }

        // PORTED_RVA: 0x4801560
        // PORTED_RVA: 0x4801568
        public float FlexibleWidth
        {
            get => _flexibleWidth;
            set => _flexibleWidth = value;
        }

        // PORTED_RVA: 0x4801570
        // PORTED_RVA: 0x4801578
        public float FlexibleHeight
        {
            get => _flexibleHeight;
            set => _flexibleHeight = value;
        }

        // PORTED_RVA: 0x4801580
        public override void Apply(LayoutElement target)
        {
            base.Apply(target);
            target.minWidth = _minWidth;
            target.minHeight = _minHeight;
            target.preferredWidth = _preferredWidth;
            target.preferredHeight = _preferredHeight;
            target.flexibleWidth = _flexibleWidth;
            target.flexibleHeight = _flexibleHeight;
        }

        // PORTED_RVA: 0x4801670
        public override void Take(LayoutElement target)
        {
            base.Take(target);
            _minWidth = target.minWidth;
            _minHeight = target.minHeight;
            _preferredWidth = target.preferredWidth;
            _preferredHeight = target.preferredHeight;
            _flexibleWidth = target.flexibleWidth;
            _flexibleHeight = target.flexibleHeight;
        }

        // PORTED_RVA: 0x4801764
        public StateLayoutElementInfo()
        {
        }
    }
}
