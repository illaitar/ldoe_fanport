// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.ProgressSector
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class ProgressSector : MonoBehaviour
    {
        [SerializeField]
        private StateGraphicColor _sectorsColorState;
        [SerializeField]
        private AlphaAnimation _animation;

        // PORTED_RVA: 0x50f0940
        public void SetState(int state)
        {
            _sectorsColorState.State = state;
            if (state > 0 && state < _sectorsColorState.MaxState)
            {
                if (!_animation.IsPlaying)
                {
                    _animation.Play();
                }
                return;
            }
            if (!_animation.IsPlaying)
            {
                return;
            }
            _animation.Stop();
            _animation.CanvasGroup.alpha = 1f;
        }

        // PORTED_RVA: 0x50f0a00
        public ProgressSector()
        {
        }
    }
}
