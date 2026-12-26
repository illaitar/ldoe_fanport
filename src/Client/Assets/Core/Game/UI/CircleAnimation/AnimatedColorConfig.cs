// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.AnimatedColorConfig
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.CircleAnimation
{
    [Serializable]
    public class AnimatedColorConfig
    {
        public Color from;
        public Color to;
        public bool useOverride;
        public bool overrideCurve;
        public AnimationCurve curve;
        public bool overrideDirection;
        public bool isPingPong;
        public bool overrideSpeed;
        public float speed;

        // PORTED_RVA: 0x4808b94
        public AnimatedColorConfig()
        {
        }
    }
}
