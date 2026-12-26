// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.SimpleAnimationLayer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [Serializable]
    public struct SimpleAnimationLayer
    {
        [SerializeField]
        private AnimationMetadata _metadata;

        [SerializeField]
        private List<AnimationInfo> _animationInfos;

        public float Length
        {
            // PORTED_RVA: 0x4f92a7c
            get => Mathf.Max(_metadata.Length, _animationInfos.Max(info => info.Length));
        }

        // PORTED_RVA: 0x4f92c68
        public void Play()
        {
            foreach (AnimationInfo info in _animationInfos)
            {
                AnimationMetadata metadata = info.OverrideMetadata ? info.Metadata : _metadata;
                TweenAnimation animation = info.Animation;
                animation.Duration = metadata.Duration;
                animation.Delay = metadata.Delay;
                if (metadata.Inverse && animation is IInvertedTweenAnimation invertedAnimation)
                {
                    invertedAnimation.PlayInvert();
                }
                else
                {
                    animation.Play();
                }
            }
        }
    }
}
