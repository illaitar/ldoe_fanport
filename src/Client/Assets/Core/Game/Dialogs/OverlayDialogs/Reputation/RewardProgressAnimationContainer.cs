// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.RewardProgressAnimationContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class RewardProgressAnimationContainer : MonoBehaviour
    {
        [SerializeField]
        private SpriteFeelAnimation _progressAnimation;
        [SerializeField]
        private StateElementBase _levelProgressState;

        [field: SerializeField]
        public RectTransform Root { get; private set; }

        [field: SerializeField]
        public Image ProgressBarImage { get; private set; }

        // PORTED_RVA: 0x4f524a0
        public bool IsPlaying => _progressAnimation.IsPlaying;

        // PORTED_RVA: 0x4f524b8
        public void PlayProgressAnimation(float from, float to, float duration, Action<TweenAnimation> animationFinishedCallback)
        {
            _progressAnimation.From = from;
            _progressAnimation.To = to;
            _progressAnimation.Duration = duration;
            _progressAnimation.AddOnFinish(animationFinishedCallback);
            _progressAnimation.Play();
        }

        // PORTED_RVA: 0x4f524fc
        public void StopProgressAnimation()
        {
            _progressAnimation.Stop();
        }

        // PORTED_RVA: 0x4f52514
        public void SetProgressInstantly(float progress)
        {
            ProgressBarImage.fillAmount = Mathf.Clamp01(progress);
        }

        // PORTED_RVA: 0x4f52544
        public void SetLevelProgressState(LevelProgressState state)
        {
            if (_levelProgressState != null)
            {
                _levelProgressState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x4f525e0
        public RewardProgressAnimationContainer()
        {
        }
    }
}
