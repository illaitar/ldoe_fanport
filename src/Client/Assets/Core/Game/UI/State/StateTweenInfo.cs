// PORTED_CLASS: Assets.Core.Game.UI.State.StateTweenInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateTweenInfo : StateInfo<TweenAnimation>
    {
        [SerializeField]
        private bool _play;

        // PORTED_RVA: 0x4805d3c
        // PORTED_RVA: 0x4805d44
        public bool Active
        {
            get => _play;
            set => _play = value;
        }

        // PORTED_RVA: 0x4805d4c
        public override void Apply(TweenAnimation target)
        {
            if (_play)
            {
                target.Play(false, null);
                return;
            }

            target.StopAndReset();
        }

        // PORTED_RVA: 0x4805d90
        public override void Take(TweenAnimation target)
        {
            _play = target.AutoPlay;
        }

        // PORTED_RVA: 0x4805da8
        public StateTweenInfo()
        {
        }
    }
}
