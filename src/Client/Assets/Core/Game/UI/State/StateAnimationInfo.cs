// PORTED_CLASS: Assets.Core.Game.UI.State.StateAnimationInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateAnimationInfo : StateInfo<Animation>
    {
        [SerializeField]
        private string _clipName;

        // PORTED_RVA: 0x47fecc0
        // PORTED_RVA: 0x47fecc8
        public string ClipName
        {
            get => _clipName;
            set => _clipName = value;
        }

        // PORTED_RVA: 0x47fecd0
        public override void Apply(Animation target)
        {
            target.Play(_clipName);
        }

        // PORTED_RVA: 0x47fecf0
        public override void Take(Animation target)
        {
            _clipName = target.clip != null ? target.clip.name : string.Empty;
        }

        // PORTED_RVA: 0x47fec64
        public void PlayEndFrame(Animation target)
        {
            target.PlayEndFrame(_clipName);
        }

        // PORTED_RVA: 0x47fedb4
        public StateAnimationInfo()
        {
        }
    }
}
