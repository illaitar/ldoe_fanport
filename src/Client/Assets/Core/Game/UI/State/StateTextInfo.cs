// PORTED_CLASS: Assets.Core.Game.UI.State.StateTextInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateTextInfo : StateInfo<TMP_Text>
    {
        [SerializeField]
        private string _text;

        // PORTED_RVA: 0x4805988
        // PORTED_RVA: 0x4805990
        public string StateText
        {
            get => _text;
            set => _text = value;
        }

        // PORTED_RVA: 0x4805998
        public override void Apply(TMP_Text target)
        {
            target.text = _text;
        }

        // PORTED_RVA: 0x48059c0
        public override void Take(TMP_Text target)
        {
            _text = target.text;
        }

        // PORTED_RVA: 0x48059fc
        public StateTextInfo()
        {
        }
    }
}
