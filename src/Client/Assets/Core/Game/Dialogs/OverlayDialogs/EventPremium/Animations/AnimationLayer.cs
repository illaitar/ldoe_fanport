// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations.AnimationLayer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations
{
    [Serializable]
    public struct AnimationLayer
    {
        [SerializeField]
        private string _layerName;

        [SerializeField]
        private AnimationLayerType _layerType;

        [SerializeField]
        private SimpleAnimationLayer _simpleAnimationLayer;

        [SerializeField]
        private StateAnimationLayer _stateAnimationLayer;

        public float Length
        {
            // PORTED_RVA: 0x4f92a0c
            get
            {
                return _layerType switch
                {
                    AnimationLayerType.Simple => _simpleAnimationLayer.Length,
                    AnimationLayerType.State => _stateAnimationLayer.Length,
                    _ => 0f
                };
            }
        }

        // PORTED_RVA: 0x4f92970
        public void Play()
        {
            switch (_layerType)
            {
                case AnimationLayerType.Simple:
                    _simpleAnimationLayer.Play();
                    break;
                case AnimationLayerType.State:
                    _stateAnimationLayer.Play();
                    break;
            }
        }
    }
}
