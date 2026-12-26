// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.ReputationLastCallDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall
{
    public sealed class ReputationLastCallDialog : ModalDialogController
    {
        [SerializeField]
        private ReputationLastCallDialogContainer _container;
        private IReputationStepController _currentStepController;
        private Awaiter<ValueTuple<bool, object>> _completionAwaiter = new Awaiter<ValueTuple<bool, object>>();
        private bool _rewardsWasTaken;

        // PORTED_RVA: 0x4f652e4
        protected override void OnInit()
        {
            base.OnInit();
            _completionAwaiter = new Awaiter<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4f6536c
        protected override void OnShow()
        {
            base.OnShow();
            ReputationLastCallDialogDescription dialogDescription =
                new ReputationLastCallDialogDescription(_manager.References.OverlayDialogs[Id].Params);
            ReputationModel model = GetParam<ReputationModel>("model");
            ReputationLastCallStepLayoutState stepLayoutState =
                GetParam<ReputationLastCallStepLayoutState>("step_layout_state");
            IEnumerable<SingleRewardInfo> singleRewardInfos =
                GetParam<IEnumerable<SingleRewardInfo>>("single_reward_infos");

            IReputationStepController stepController = stepLayoutState switch
            {
                ReputationLastCallStepLayoutState.EventFinished => new ReputationEventFinishedStepController(
                    _manager,
                    _container,
                    dialogDescription.EventFinishedStep,
                    singleRewardInfos),
                ReputationLastCallStepLayoutState.LastCall => new ReputationLastCallStepController(
                    _manager,
                    _container,
                    dialogDescription.LastCallStep,
                    model,
                    singleRewardInfos),
                _ => throw new ArgumentOutOfRangeException()
            };

            _rewardsWasTaken = false;
            _container.SetStepLayoutState(stepLayoutState);
            _currentStepController?.Deactivate();
            _currentStepController = stepController;
            _currentStepController.Activate();
            Attach();
        }

        // PORTED_RVA: 0x4f6588c
        private void Attach()
        {
            _currentStepController.Completed += OnStepCompleted;
        }

        // PORTED_RVA: 0x4f6597c
        private void OnStepCompleted(bool rewardsWasTaken)
        {
            _rewardsWasTaken = rewardsWasTaken;
            Hide();
        }

        // PORTED_RVA: 0x4f6598c
        protected override void OnBackgroundButtonClick()
        {
            _rewardsWasTaken = false;
            Hide();
        }

        // PORTED_RVA: 0x4f65998
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4f659a0
        protected override void OnHide()
        {
            base.OnHide();
            _completionAwaiter.Complete((true, (object)_rewardsWasTaken));
            Detach();
        }

        // PORTED_RVA: 0x4f65b54
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return _completionAwaiter;
        }

        // PORTED_RVA: 0x4f65a60
        private void Detach()
        {
            _currentStepController.Completed -= OnStepCompleted;
        }

        // PORTED_RVA: 0x4f65b5c
        protected override void OnDispose()
        {
            Detach();
            _currentStepController.Deactivate();
        }

        // PORTED_RVA: 0x4f65c10
        public ReputationLastCallDialog()
        {
        }
    }
}
