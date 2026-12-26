// PORTED_CLASS: Assets.Core.Any.BattlerHud.UiHudBattlerController
using Assets.Core.Any.Tween;
using Assets.Core.Game;
using UnityEngine;

namespace Assets.Core.Any.BattlerHud
{
    public abstract class UiHudBattlerController : ControllerBase
    {
        [SerializeField]
        private AlphaAnimation _enableAnimation;

        // PORTED_RVA: 0x5344c7c
        protected void SetVisibleState(bool state)
        {
            if (state)
            {
                AnimateShow(0f, 0f);
            }
            else
            {
                AnimateHide(0f, 0f);
            }
        }

        // PORTED_RVA: 0x5344f9c
        protected void AnimateShow(float delay, float duration)
        {
            _enableAnimation.Delay = delay;
            _enableAnimation.Duration = duration;
            _enableAnimation.Play();
        }

        // PORTED_RVA: 0x5344fc8
        protected void AnimateHide(float delay, float duration)
        {
            _enableAnimation.Delay = delay;
            _enableAnimation.Duration = duration;
            _enableAnimation.PlayInvert();
        }

        // PORTED_RVA: 0x5345434
        protected UiHudBattlerController()
        {
        }
    }
}
