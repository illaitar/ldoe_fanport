// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.CircleSegmentAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.CircleAnimation
{
    public class CircleSegmentAnimation
    {
        private readonly AnimationGroupConfig _mainConfig;
        private readonly CircleAnimationColor _segmentAnimation;
        public int CurrentState;

        // PORTED_RVA: 0x4808f98
        public CircleSegmentAnimation(AnimationGroupConfig mainConfig)
        {
            _mainConfig = mainConfig;
            _segmentAnimation = new CircleAnimationColor(mainConfig, mainConfig.Configs[CurrentState]);
            CurrentState = -1;
        }

        // PORTED_RVA: 0x48090cc
        public void SetState(int state)
        {
            if (CurrentState == state)
            {
                return;
            }

            _segmentAnimation.Stop();
            CurrentState = state;
            _segmentAnimation.SetConfig(_mainConfig.Configs[state]);
            _segmentAnimation.Reset();
            _segmentAnimation.Play();
        }

        // PORTED_RVA: 0x48092d4
        public void Update()
        {
            _segmentAnimation.Update();
        }

        // PORTED_RVA: 0x48092e8
        public Color GetCurrentColor()
        {
            return _segmentAnimation.Value;
        }
    }
}
