// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.StatRecoveryMercenaryPerkStateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class StatRecoveryMercenaryPerkStateController : BaseMercenaryPerkButtonStateController
    {
        private readonly StatRecoveryMercenaryPerkDescription _statDescription;
        private readonly IResource _stat;

        // PORTED_RVA: 0x4cf9dc0
        public StatRecoveryMercenaryPerkStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _statDescription = (StatRecoveryMercenaryPerkDescription)_basePerkDescription;
            _stat = _mercenaryCharacterModel.Stats[_statDescription.StatId];
            _perkContainer.TimerGO.SetSafeActive(true);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x4cf9f84
        private void Attach()
        {
            _stat.AmountChanged += OnStatAmountChanged;
        }

        // PORTED_RVA: 0x4cfa074
        private void Detach()
        {
            _stat.AmountChanged -= OnStatAmountChanged;
        }

        // PORTED_RVA: 0x4cfa168
        private void UpdateProgress()
        {
            float progress = (float)(_stat.GetAmount() / _statDescription.MaxStatAmount.Generate(Context.Player, Context.StandardArguments));
            UpdateProgressBar(progress);
            UpdatePercentages(progress);
        }

        // PORTED_RVA: 0x4cfa2dc
        private void UpdatePercentages(float progress)
        {
            int percent = (int)(progress * 100f);
            _perkContainer.Timer.text = progress <= 0f ? string.Empty : string.Format("{0}%", percent);
        }

        // PORTED_RVA: 0x4cfa3c8
        protected override void OnPush()
        {
            if (!CheckAvailable())
            {
                return;
            }

            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4cfa48c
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
        }

        // PORTED_RVA: 0x4cfa608
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4cfa60c
        private void OnStatAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (newValue < _statDescription.MaxStatAmount.Generate(Context.Player, Context.StandardArguments))
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4cfa70c
        protected override void UpdateNotActiveView()
        {
        }

        // PORTED_RVA: 0x4cfa710
        protected override void UpdateActiveView()
        {
            UpdateIcons();
            UpdateProgress();
            UpdateProgressBarColor();
            if (IsReady())
            {
                ResetAllTriggers();
                Container.Animator.SetTrigger(_glowingTrigger);
            }
        }

        // PORTED_RVA: 0x4cfa79c
        private bool IsReady()
        {
            return _stat.GetAmount() >= _statDescription.ReadyPerkStatAmount.Generate(Context.Player, Context.StandardArguments);
        }

        // PORTED_RVA: 0x4cfa8f4
        protected override void UpdateKnockView()
        {
        }

        // PORTED_RVA: 0x4cfa8f8
        protected override void OnStateChanged(MercenaryPerkState oldState, MercenaryPerkState newState)
        {
            ResetAllTriggers();
            UpdateIcons();
            UpdateProgressBarColor();

            if (newState == MercenaryPerkState.Knock)
            {
                UpdateProgressBar(0f);
                UpdatePercentages(0f);
                Container.Animator.SetTrigger(_deadTrigger);
                _perkContainer.DeathState.State = 1;
            }
            else if (newState == MercenaryPerkState.Active)
            {
                UpdateProgress();
                Container.Animator.SetTrigger(CalcAnimatorTriggerForActiveState(oldState));
                _perkContainer.DeathState.State = 0;
            }
            else if (newState == MercenaryPerkState.NotActive)
            {
                UpdateProgressBar(0f);
                UpdatePercentages(0f);
                Container.Animator.SetTrigger(_immediatelyDeactivateTrigger);
                _perkContainer.DeathState.State = 0;
            }
        }

        // PORTED_RVA: 0x4cfaa7c
        private int CalcAnimatorTriggerForActiveState(MercenaryPerkState oldState)
        {
            bool ready = IsReady();
            if (oldState == MercenaryPerkState.Knock)
            {
                return ready ? _revivalTrigger : _hideTrigger;
            }

            return ready ? _immediatelyActivateTrigger : _immediatelyDeactivateTrigger;
        }

        // PORTED_RVA: 0x4cfaac8
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
