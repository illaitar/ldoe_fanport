// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.TimeRecoveryMercenaryPerkStateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class TimeRecoveryMercenaryPerkStateController : BaseMercenaryPerkButtonStateController
    {
        private readonly TimeRecoveryMercenaryPerkDescription _perkDescription;
        private bool _isTimerRun;

        // PORTED_RVA: 0x4cfacac
        public TimeRecoveryMercenaryPerkStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _perkDescription = (TimeRecoveryMercenaryPerkDescription)_basePerkDescription;
            UpdateView();
        }

        // PORTED_RVA: 0x4cfadb0
        protected override void OnPush()
        {
            if (!CheckAvailable())
            {
                return;
            }

            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4cfae78
        protected override void OnUp()
        {
            if (!CheckAvailable())
            {
                return;
            }

            Container.RootTransform.localScale = Vector3.one;
            _basePerkDescription.UpReward.Award(_mercenaryCharacterModel, Context.StandardArguments);
            UpdateView();
            ResetAllTriggers();
            Container.Animator.SetTrigger(_hideTrigger);
            _isTimerRun = true;
        }

        // PORTED_RVA: 0x4cfaffc
        private void UpdateTimer(float time)
        {
            _perkContainer.TimerGO.SetSafeActive(time > 0f);
            if (time > 0f)
            {
                _perkContainer.Timer.text = TextHelper.ParsTimeSecondsDeciseconds(time);
            }
        }

        // PORTED_RVA: 0x4cfb0b8
        private float CalcLeftTime()
        {
            double coolDown = _perkDescription.CoolDownTime.Generate(Context.Player, Context.StandardArguments);
            double now = Context.TsNow.Now;
            double lastActivation = _perkDescription.LastActivationTime.Generate(Context.Player, Context.StandardArguments);
            return Mathf.Max((float)(coolDown - (now - lastActivation)), 0f);
        }

        // PORTED_RVA: 0x4cfb2e4
        private float CalcProgress()
        {
            double coolDown = _perkDescription.CoolDownTime.Generate(Context.Player, Context.StandardArguments);
            double lastActivation = _perkDescription.LastActivationTime.Generate(Context.Player, Context.StandardArguments);
            double now = Context.TsNow.Now;
            return (float)((now - lastActivation) / coolDown);
        }

        // PORTED_RVA: 0x4cfb4d8
        protected override void OnUpdate()
        {
            if (_isTimerRun)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4cfb4ec
        protected override void UpdateNotActiveView()
        {
        }

        // PORTED_RVA: 0x4cfb4f0
        protected override void UpdateActiveView()
        {
            UpdateIcons();
            UpdateProgressBarColor();
            UpdateProgressBar(CalcProgress());
            float leftTime = CalcLeftTime();
            UpdateTimer(leftTime);
            if (leftTime <= 0f)
            {
                _isTimerRun = false;
                ResetAllTriggers();
                Container.Animator.SetTrigger(_glowingTrigger);
            }
        }

        // PORTED_RVA: 0x4cfb5b4
        protected override void UpdateKnockView()
        {
        }

        // PORTED_RVA: 0x4cfb5b8
        protected override void OnStateChanged(MercenaryPerkState oldState, MercenaryPerkState newState)
        {
            ResetAllTriggers();
            UpdateIcons();
            UpdateProgressBarColor();

            if (newState == MercenaryPerkState.Knock)
            {
                UpdateProgressBar(0f);
                UpdateTimer(0f);
                Container.Animator.SetTrigger(_deadTrigger);
                _perkContainer.DeathState.State = 1;
                _isTimerRun = false;
            }
            else if (newState == MercenaryPerkState.Active)
            {
                float leftTime = CalcLeftTime();
                _isTimerRun = leftTime > 0f;
                Container.Animator.SetTrigger(CalcAnimatorTriggerForActiveState(oldState));
                UpdateProgressBar(CalcProgress());
                UpdateTimer(leftTime);
                _perkContainer.DeathState.State = 0;
            }
            else if (newState == MercenaryPerkState.NotActive)
            {
                UpdateProgressBar(0f);
                UpdateTimer(0f);
                Container.Animator.SetTrigger(_immediatelyDeactivateTrigger);
                _perkContainer.DeathState.State = 0;
                _isTimerRun = false;
            }
        }

        // PORTED_RVA: 0x4cfb7b0
        private int CalcAnimatorTriggerForActiveState(MercenaryPerkState oldState)
        {
            if (oldState == MercenaryPerkState.Knock)
            {
                return _isTimerRun ? _hideTrigger : _revivalTrigger;
            }

            return _isTimerRun ? _immediatelyDeactivateTrigger : _immediatelyActivateTrigger;
        }
    }
}
