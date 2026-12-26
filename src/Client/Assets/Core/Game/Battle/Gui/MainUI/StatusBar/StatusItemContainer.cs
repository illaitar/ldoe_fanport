// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.StatusItemContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class StatusItemContainer : MonoBehaviour
    {
        public GameObject Root;

        [Space]
        public StateElementBase CriticalState;

        [Space]
        public bool UseProgressBar;
        public Image ProgressBar;
        public bool AnimateProgressBar;
        public int AnimationFrames;

        [Space]
        [SerializeField]
        private CustomText _stackCountText;

        [Space]
        [SerializeField]
        private StateElementBase _stackCountState;

        [SerializeField]
        private StateElementBase _dangerousStackCountState;

        [SerializeField]
        private Animation _increaseStackAnimation;

        [SerializeField]
        private Animation _dangerousStackAnimation;

        private float _targetProgress;
        private float _progressDelta;
        private int _prevStackCount;
        private bool _isDangerousActive;

        public int DangerousStackLevel
        {
            // PORTED_RVA: 0x4ccf284
            get;
            // PORTED_RVA: 0x4ccf28c
            set;
        }

        // PORTED_RVA: 0x4ccf294
        public float CurrentProgress => UseProgressBar ? ProgressBar.fillAmount : 0f;

        // PORTED_RVA: 0x4ccf2bc
        public bool HasReachedTarget => !UseProgressBar || Mathf.Approximately(ProgressBar.fillAmount, _targetProgress);

        // PORTED_RVA: 0x4ccbcf4
        public void ResetAnimations()
        {
            StopStackIncreaseAnimation();
            StopDangerousAnimation();
        }

        // PORTED_RVA: 0x4ccf5c8
        public void SetStackCount(int count)
        {
            if (_stackCountText == null || _stackCountState == null)
            {
                return;
            }

            if (count > _prevStackCount)
            {
                PlayStackIncreaseAnimation();
            }
            else if (count < _prevStackCount)
            {
                StopStackIncreaseAnimation();
            }

            _prevStackCount = count;
            if (DangerousStackLevel > 0 && count >= DangerousStackLevel && !_isDangerousActive)
            {
                _isDangerousActive = true;
                PlayDangerousAnimation();
            }
            else if (count < DangerousStackLevel && _isDangerousActive)
            {
                _isDangerousActive = false;
                StopDangerousAnimation();
            }

            _stackCountState.State = count > 0 ? 1 : 0;
            if (_dangerousStackCountState != null)
            {
                _dangerousStackCountState.State = count;
            }

            if (count > 0)
            {
                _stackCountText.text = count.ToString();
            }
        }

        // PORTED_RVA: 0x4ccf768
        private void PlayStackIncreaseAnimation()
        {
            if (_increaseStackAnimation == null || _increaseStackAnimation.clip == null)
            {
                return;
            }

            AnimationState state = _increaseStackAnimation[_increaseStackAnimation.clip.name];
            state.speed = 1f;
            state.time = 0f;
            _increaseStackAnimation.Play();
        }

        // PORTED_RVA: 0x4ccf360
        private void StopStackIncreaseAnimation()
        {
            if (_increaseStackAnimation == null || _increaseStackAnimation.clip == null)
            {
                return;
            }

            AnimationState state = _increaseStackAnimation[_increaseStackAnimation.clip.name];
            state.time = 0f;
            state.speed = 1f;
            _increaseStackAnimation.Play();
            _increaseStackAnimation.Sample();
            _increaseStackAnimation.Stop();
        }

        // PORTED_RVA: 0x4ccf7e4
        private void PlayDangerousAnimation()
        {
            if (_dangerousStackAnimation == null || _dangerousStackAnimation.clip == null)
            {
                return;
            }

            AnimationState state = _dangerousStackAnimation[_dangerousStackAnimation.clip.name];
            state.speed = 1f;
            state.time = 0f;
            _dangerousStackAnimation.Play();
        }

        // PORTED_RVA: 0x4ccf494
        private void StopDangerousAnimation()
        {
            if (_dangerousStackAnimation == null || _dangerousStackAnimation.clip == null)
            {
                return;
            }

            AnimationState state = _dangerousStackAnimation[_dangerousStackAnimation.clip.name];
            state.time = 0f;
            state.speed = 1f;
            _dangerousStackAnimation.Play();
            _dangerousStackAnimation.Sample();
            _dangerousStackAnimation.Stop();
        }

        // PORTED_RVA: 0x4ccbcc8
        public void DrawProgressImmediate(float progress)
        {
            if (!UseProgressBar)
            {
                return;
            }

            _targetProgress = progress;
            ProgressBar.fillAmount = Mathf.Clamp01(progress);
        }

        // PORTED_RVA: 0x4ccc0c4
        public void DrawProgress(float progress)
        {
            if (!UseProgressBar || Mathf.Approximately(_targetProgress, progress))
            {
                return;
            }

            if (progress > 0f && AnimateProgressBar)
            {
                if (progress < _targetProgress && _targetProgress - ProgressBar.fillAmount > 0.01f)
                {
                    return;
                }
            }
            else if (!AnimateProgressBar)
            {
                DrawProgressImmediate(progress);
                return;
            }

            _targetProgress = progress;
            _progressDelta = Mathf.Abs((progress - ProgressBar.fillAmount) / AnimationFrames);
        }

        // PORTED_RVA: 0x4ccf860
        public void DrawProgress(float progress, float totalAnimationDistance)
        {
            if (!UseProgressBar)
            {
                return;
            }

            _targetProgress = progress;
            if (AnimateProgressBar)
            {
                _progressDelta = totalAnimationDistance / AnimationFrames;
            }
            else
            {
                DrawProgressImmediate(progress);
            }
        }

        // PORTED_RVA: 0x4ccf88c
        public void ContinueDrawProgress(float progress)
        {
            if (UseProgressBar)
            {
                _targetProgress = progress;
            }
        }

        // PORTED_RVA: 0x4ccf89c
        private void Update()
        {
            if (!UseProgressBar || Mathf.Approximately(ProgressBar.fillAmount, _targetProgress))
            {
                return;
            }

            ProgressBar.fillAmount = Mathf.MoveTowards(ProgressBar.fillAmount, _targetProgress, _progressDelta);
        }

        // PORTED_RVA: 0x4ccf988
        public StatusItemContainer()
        {
            AnimationFrames = 30;
        }
    }
}
