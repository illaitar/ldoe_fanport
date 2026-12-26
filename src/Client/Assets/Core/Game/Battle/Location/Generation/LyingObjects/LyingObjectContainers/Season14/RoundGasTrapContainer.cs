// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.RoundGasTrapContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class RoundGasTrapContainer : SimpleDoorContainer
    {
        private readonly int StopedAnimationKey;

        // PORTED_RVA: 0x4afb7b8
        public override void InitTrigger(bool state)
        {
            SetOpened(state);
            if (state)
            {
                OpenAnimation(false);
            }
            else
            {
                CloseAnimation(false);
            }
        }

        // PORTED_RVA: 0x4afb80c
        protected override void CloseAnimation(bool immediately)
        {
            StopSound();
            if (Animator != null)
            {
                Animator.SetTrigger(StopedAnimationKey);
            }
            else if (TweenAnimation != null)
            {
                TweenAnimation.Stop();
            }
        }

        // PORTED_RVA: 0x4afb8e0
        public RoundGasTrapContainer()
        {
            StopedAnimationKey = Animator.StringToHash("stop");
        }
    }
}
