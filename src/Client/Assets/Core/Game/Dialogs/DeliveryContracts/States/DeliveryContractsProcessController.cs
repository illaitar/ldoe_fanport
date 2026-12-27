// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.States.DeliveryContractsProcessController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.States
{
    public class DeliveryContractsProcessController : DeliveryContractsDialogStateBase
    {
        private DeliveryContractViewDescription _contractViewDescription;
        private DeliveryContractCurrentProcessController _currentContract;
        private DeliveryContractsEventViewDescription _currentEvent;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x51fe1d4
        public DeliveryContractsProcessController(GameManager manager, DeliveryContractsDialogContainer container, DeliveryViewDescription viewDescription, DeliveryContractsViewModel viewModel)
            : base(manager, container, viewDescription, viewModel)
        {
        }

        // PORTED_RVA: 0x5206430
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5206434
        protected override void OnActivate()
        {
            _contractViewDescription = _viewDescription.Contracts[_viewModel.CurrentContract];
            _currentContract = new DeliveryContractCurrentProcessController(_manager, _viewModel, _contractViewDescription, _container.CurrentItem);
            _currentContract.Init();
            _container.RadioWave.Stop(true);
            UpdateProcess(_viewModel.CurrentEventIndex == 0, false);
            ManageAdditionalRewardVisibility();
        }

        // PORTED_RVA: 0x5206564
        private void UpdateProcess(bool start, bool wait)
        {
            _container.QuestLabel.text = LocalizationManager.GetTermTranslation(start ? _viewDescription.StartDeliveryText : _viewDescription.ProcessDeliveryText, true);
            _container.QuestState.State = 0;
            if (!_viewModel.CanFinalize)
            {
                _container.QuestFinalizeState.State = 0;
                _container.CurrentItem.Progress.SetProgress(_viewModel.CurrentEventIndex, !wait);
                _container.RadioWave.SetRandomValue();
                PlayRadioWaveSound();
                _container.StartCoroutine(Process(start || wait));
            }
            else
            {
                _container.CurrentItem.Progress.SetProgress(_viewModel.CurrentEventIndex + 1, !wait);
                _container.RadioWave.Stop();
                StopRadioWaveSound(1f);
                _container.StartCoroutine(ProcessLastStep(wait, start));
            }
        }

        // PORTED_RVA: 0x520675c
        private void ManageAdditionalRewardVisibility()
        {
            _container.CurrentItem.RewardsQuantityGroup.State = _viewDescription.Contracts[_viewModel.CurrentContract].AdditionalRewardAmountLabel != 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x5206944
        private void PlayRadioWaveSound()
        {
            StopRadioWaveSound(0.1f);
            _sound = _manager.SoundManager.PlaySound("sounds_other_radio");
        }

        // PORTED_RVA: 0x52067f8
        private void StopRadioWaveSound(float fade)
        {
            _sound?.Stop(fade);
            _sound = null;
        }

        // PORTED_RVA: 0x52068b8
        private IEnumerator ProcessLastStep(bool wait, bool start = false)
        {
            if (wait)
            {
                yield return new WaitForSeconds(start ? 2f : 1f);
            }
            _currentContract.UpdateView();
            _container.QuestFinalizeState.State = 1;
        }

        // PORTED_RVA: 0x52069c0
        private IEnumerator Process(bool wait = true)
        {
            if (wait)
            {
                yield return new WaitForSeconds(1f);
            }
            NextEvent();
        }

        // PORTED_RVA: 0x5206a90
        private void NextEvent()
        {
            if (_viewModel.CurrentEventIndex >= _viewModel.Events.Count)
            {
                _viewModel.CallComplete();
                UpdateProcess(false, true);
                return;
            }
            string eventId = _viewModel.Events[_viewModel.CurrentEventIndex];
            if (string.IsNullOrEmpty(eventId))
            {
                _viewModel.NextEvent();
                UpdateProcess(false, true);
                return;
            }
            _currentEvent = _manager.References.DeliveryContractsView.Events[eventId];
            _manager.SoundManager.PlaySound("sounds_other_radio_contact");
            string type = _currentEvent.Type;
            if (type == "choice")
            {
                _container.QuestLabel.text = LocalizationManager.GetTermTranslation(_currentEvent.Text, true);
                _container.QuestConfirmLabel.text = LocalizationManager.GetTermTranslation(_currentEvent.Choice1, true);
                _container.QuestSkipLabel.text = LocalizationManager.GetTermTranslation(_currentEvent.Choice2, true);
                _container.QuestState.State = 1;
            }
            else if (type == "simple")
            {
                ProcessEvent();
                _container.QuestState.State = 2;
            }
        }

        // PORTED_RVA: 0x52075b8
        private void OnQuestConfirmButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_key_beep");
            _container.QuestState.State = 2;
            ProcessEvent();
        }

        // PORTED_RVA: 0x520763c
        private void OnQuestSkipButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_key_beep");
            _viewModel.NextEvent();
            UpdateProcess(false, true);
            _manager.AnalyticsManager.CustomTrack(true, true, _viewModel.ViewDescription.AnalyticsCategory, "event_choices", _currentEvent.Id, 0, "choice_2");
        }

        // PORTED_RVA: 0x5207734
        private void OnQuestNextButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_key_beep");
            UpdateProcess(false, true);
        }

        // PORTED_RVA: 0x52077a0
        private ISyncPriceAction GetInsuranceAction()
        {
            if (string.IsNullOrEmpty(_viewModel.CurrentContract))
            {
                return _manager.References.SyncActions[_viewDescription.InsuranceActionId];
            }
            DeliveryContractViewDescription contract = _viewDescription.Contracts[_viewModel.CurrentContract];
            string actionId = string.IsNullOrEmpty(contract.OverrideInsuranceActionId) ? _viewDescription.InsuranceActionId : contract.OverrideInsuranceActionId;
            return _manager.References.SyncActions[actionId];
        }

        // PORTED_RVA: 0x5206db0
        private void ProcessEvent()
        {
            int oldReputationAmount = (int)_manager.Player.Resources[_contractViewDescription.RewardResourceId].GetAmount();
            if (_viewModel.CheckEvent())
            {
                _container.QuestLabel.text = LocalizationManager.GetTermTranslation(_currentEvent.SuccessText, true);
                IReward reward = _manager.References.Actions[_currentEvent.RewardId].Reward;
                IEnumerable<SingleRewardInfo> rewardInfoList = RewardInfoCalculator.GetInfo(reward, _manager, _manager.EntityContext.Arguments);
                reward.Award(_manager.Player);
                SendEventSuccessAnalytics(rewardInfoList, oldReputationAmount);
            }
            else
            {
                bool checkInsuranceRequirement = GetInsuranceAction().CheckRequirement(_manager.Player);
                if (!checkInsuranceRequirement)
                {
                    _container.QuestLabel.text = LocalizationManager.GetTermTranslation(_currentEvent.InsuranceText, true);
                    SendEventFailAnalytics(oldReputationAmount, false, false);
                }
                else
                {
                    DeliveryContractsPenaltyViewDescription penalty = _manager.References.DeliveryContractsView.Penalty[_currentEvent.Penalty];
                    _container.QuestLabel.text = LocalizationManager.GetTermTranslation(penalty.Text, true);
                    if (penalty.Type == "waste_last_stack")
                    {
                        if (_viewModel.WasteLastStack())
                        {
                            SendEventFailAnalytics(oldReputationAmount, true, true);
                        }
                        else
                        {
                            _manager.References.Actions[penalty.RewardId].Reward.Award(_manager.Player);
                            SendEventFailAnalytics(oldReputationAmount, true, false);
                        }
                    }
                    else if (penalty.Type == "waste_points")
                    {
                        _manager.References.Actions[penalty.RewardId].Reward.Award(_manager.Player);
                        SendEventFailAnalytics(oldReputationAmount, true, false);
                    }
                    else
                    {
                        SendEventFailAnalytics(oldReputationAmount, true, false);
                    }
                }
            }
            _viewModel.NextEvent();
        }

        // PORTED_RVA: 0x5207b6c
        private void SendEventFailAnalytics(int oldReputationAmount, bool checkInsuranceRequirement, bool isWasteLastStack)
        {
            int value = -999;
            if (!checkInsuranceRequirement)
            {
                value = 1000;
            }
            if (checkInsuranceRequirement && !isWasteLastStack)
            {
                int currentReputationAmount = (int)_manager.Player.Resources[_contractViewDescription.RewardResourceId].GetAmount();
                value = currentReputationAmount - oldReputationAmount;
            }
            _manager.AnalyticsManager.CustomTrack(true, true, _viewModel.ViewDescription.AnalyticsCategory, "event_choices", _currentEvent.Id, value, "choice_1");
        }

        // PORTED_RVA: 0x52078b8
        private void SendEventSuccessAnalytics(IEnumerable<SingleRewardInfo> rewardInfoList, int oldReputationAmount)
        {
            int value = 999;
            if (!rewardInfoList.Any(rewardInfo => _manager.References.ResourceDescriptions.ContainsKey(rewardInfo.Id)))
            {
                int currentReputationAmount = (int)_manager.Player.Resources[_contractViewDescription.RewardResourceId].GetAmount();
                value = currentReputationAmount - oldReputationAmount;
            }
            _manager.AnalyticsManager.CustomTrack(true, true, _viewModel.ViewDescription.AnalyticsCategory, "event_choices", _currentEvent.Id, value, "choice_1");
        }

        // PORTED_RVA: 0x5207d6c
        protected override void OnDeactivate()
        {
            _currentContract.Dispose();
            _container.CurrentItem.Progress.Dispose();
        }

        // PORTED_RVA: 0x5207dac
        protected override void Attach()
        {
            _container.QuestConfirmButton.onClick.AddListener(OnQuestConfirmButtonClick);
            _container.QuestSkipButton.onClick.AddListener(OnQuestSkipButtonClick);
            _container.QuestNextButton.onClick.AddListener(OnQuestNextButtonClick);
        }

        // PORTED_RVA: 0x5207efc
        protected override void Detach()
        {
            _container.QuestConfirmButton.onClick.RemoveListener(OnQuestConfirmButtonClick);
            _container.QuestSkipButton.onClick.RemoveListener(OnQuestSkipButtonClick);
            _container.QuestNextButton.onClick.RemoveListener(OnQuestNextButtonClick);
        }

        // PORTED_RVA: 0x520804c
        protected override void OnDispose()
        {
            _container.StopAllCoroutines();
            _container.CurrentItem.Progress.Dispose();
        }
    }
}
