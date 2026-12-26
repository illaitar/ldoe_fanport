// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportExperienceNotifyDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportExperienceNotifyDialogController : ModalDialogController
    {
        public Image Icon;
        public Localize ExperienceTextLocalize;
        public CounterAnimation CounterAnimation;
        public SpriteFeelAnimation BarAnimation;
        private TransportModelsDialogViewDescription _transportDialogViewDescription;
        private TransportByInventoryPartViewDescription _transportByPartViewDescription;
        private const float AnimationDuration = 0.8f;
        private Coroutine _hideCoroutine;
        private IExperienceResource _experience;
        private float _animationDelay;
        private bool _isContinue;

        // PORTED_RVA: 0x5275cfc
        public override bool BlockingDpad => false;

        // PORTED_RVA: 0x5275d04
        public override bool IsDecorativeNotification => true;

        // PORTED_RVA: 0x5275d6c
        protected override string AppearAnimation => "RewardNotify_Show";

        // PORTED_RVA: 0x5275dac
        protected override string HideAnimation => "RewardNotify_Hide";

        // PORTED_RVA: 0x5275d0c
        protected override void OnInit()
        {
            base.OnInit();
            CounterAnimation.Format = "0";
        }

        // PORTED_RVA: 0x5275dec
        public void SetupAndShow()
        {
            if (!IsShow && _hideCoroutine == null)
            {
                _isContinue = false;
                Show();
                _animationDelay = 0.3f;
                _hideCoroutine = StartCoroutine(DelayedHide(2f));
            }
            else
            {
                _isContinue = true;
                StopCoroutine(_hideCoroutine);
                _animationDelay = 0f;
                _hideCoroutine = StartCoroutine(DelayedHide(1.5f));
            }

            _experience = _manager.Player.Transport.Get<TransportModel>("motorcycle").Resources.Get<IExperienceResource>("experience");
            UpdateView(true);
            Attach();
        }

        // PORTED_RVA: 0x5276030
        private void UpdateView(bool immediately = false)
        {
            int amount = (int)_experience.GetAmount();
            int lastMax = _experience.CurrentLevelIndex == 0 ? 0 : _experience.Levels[_experience.CurrentLevelIndex - 1].ExperienceAmount;
            int max = _experience.Levels[_experience.CurrentLevelIndex].ExperienceAmount;
            float fillAmount = (amount - lastMax) / (float)(max - lastMax);
            BarAnimation.StopAndReset();
            if (amount < max || immediately)
            {
                BarAnimation.Duration = 0.8f;
                BarAnimation.Delay = _animationDelay;
                BarAnimation.From = immediately ? fillAmount : (_isContinue ? BarAnimation.Progress.fillAmount : BarAnimation.To);
                BarAnimation.To = fillAmount;
            }
            else
            {
                float currentValue = CounterAnimation.To;
                float durationPart1 = currentValue == amount ? 0f : Mathf.Clamp01((max - currentValue) / (amount - currentValue)) * 0.8f;
                float durationPart2 = 0.8f - durationPart1;
                BarAnimation.Duration = durationPart1;
                BarAnimation.Delay = _animationDelay;
                BarAnimation.From = _isContinue ? BarAnimation.Progress.fillAmount : BarAnimation.To;
                BarAnimation.To = 1f;
                BarAnimation.AddOnFinish(_ =>
                {
                    amount = (int)_experience.GetAmount();
                    lastMax = _experience.CurrentLevelIndex == 0 ? 0 : _experience.Levels[_experience.CurrentLevelIndex - 1].ExperienceAmount;
                    max = _experience.Levels[_experience.CurrentLevelIndex].ExperienceAmount;
                    fillAmount = (amount - lastMax) / (float)(max - lastMax);
                    BarAnimation.Delay = 0f;
                    BarAnimation.Duration = durationPart2;
                    BarAnimation.From = 0f;
                    BarAnimation.To = fillAmount;
                    BarAnimation.Play();
                });
            }

            BarAnimation.Play(immediately);
            CounterAnimation.Duration = 0.8f;
            CounterAnimation.Delay = _animationDelay;
            CounterAnimation.StopAndReset();
            CounterAnimation.From = immediately ? amount : (_isContinue ? CounterAnimation.CurrentValue : CounterAnimation.To);
            CounterAnimation.To = amount;
            CounterAnimation.Play(immediately);
        }

        // PORTED_RVA: 0x5275fb4
        private IEnumerator DelayedHide(float delay)
        {
            yield return new WaitForSeconds(delay);
            CallBackgroundButtonClick();
            _hideCoroutine = null;
        }

        // PORTED_RVA: 0x5276858
        private void StopHideCoroutine()
        {
            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine);
            }

            _hideCoroutine = null;
        }

        // PORTED_RVA: 0x5276888
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
        }

        // PORTED_RVA: 0x5276a74
        protected override void OnHidden()
        {
            BarAnimation.Stop();
            CounterAnimation.Stop();
            StopHideCoroutine();
        }

        // PORTED_RVA: 0x5276ab8
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x5276abc
        private void OnExperienceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5276ac4
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
        }

        // PORTED_RVA: 0x527667c
        private void Attach()
        {
            _experience.AmountChanged += OnExperienceChanged;
            _experience.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x52768a4
        private void Detach()
        {
            if (_experience != null)
            {
                _experience.AmountChanged -= OnExperienceChanged;
                _experience.LevelChanged -= OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x5276ac8
        public override void Dispose()
        {
            StopHideCoroutine();
            Detach();
            BarAnimation.Stop();
            CounterAnimation.Stop();
            base.Dispose();
        }

        // PORTED_RVA: 0x5276b10
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5276ba4
        public TransportExperienceNotifyDialogController()
        {
        }
    }
}
