// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.AnimationGroupConfig
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.CircleAnimation
{
    [Serializable]
    public class AnimationGroupConfig
    {
        public float speed;
        public bool isPingPong;
        public AnimationCurve curve;
        public AnimatedColorConfig[] Configs;

        // PORTED_RVA: 0x4808b9c
        public AnimationGroupConfig()
        {
        }
    }
}
