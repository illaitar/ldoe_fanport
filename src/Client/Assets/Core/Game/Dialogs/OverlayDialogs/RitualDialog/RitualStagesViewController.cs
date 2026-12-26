// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualStagesViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualStagesViewController
    {
        private const string ReceivedStageRewardsId = "received_stage_rewards";
        private const string CompletedRitualsCountId = "completed_rituals_count";
        private const string CurrentOfferedRewardsId = "current_offered_rewards";
        private const string CurrentOfferedRewardsStageId = "current_offered_rewards_stage_id";
        private const string AppliedThreatsId = "applied_threats";
        private const string CurrentSelectedRewardId = "current_selected_reward_id";

        private readonly PlayerStorageModel _ritualStorageModel;
        private readonly RitualStageContainer _leftStageContainer;
        private readonly RitualStageContainer _rightStageContainer;
        private string _currentSelectedReward;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4f43400
        public RitualDialogViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x4f3bd60
        public RitualStagesViewController(
            GameManager manager,
            PlayerStorageModel storageModel,
            RitualDialogViewDescription viewDescription,
            RitualDialogContainer container)
        {
            _ritualStorageModel = storageModel;
            ViewDescription = viewDescription;
            _manager = manager;
            _leftStageContainer = container.LeftStageContainer;
            _rightStageContainer = container.RightStageContainer;
        }

        // PORTED_RVA: 0x4f3c864
        public void SetupStages()
        {
            DisposeViewItems();
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            SetupLeftStage(receivedRewards);
            SetupRightStage(receivedRewards);
        }

        // PORTED_RVA: 0x4f3d29c
        public void ProceedStartStage(IResource currencyResource)
        {
            PayCurrencyResource(currencyResource);
            AddSelectedRewardToModel();
            ApplyThreats();
        }

        // PORTED_RVA: 0x4f36f04
        public void ProceedCompleted(IActionDescription action)
        {
            action.Make(_manager.Player, RitualDialogController.GetArgs(_manager));
            AwardReceivedRewards();
            ResetDataToCompletedState();
        }

        // PORTED_RVA: 0x4f3a654
        public void ResetDataToCompletedState()
        {
            int completedCount = _ritualStorageModel.PropertiesNode.GetInt(CompletedRitualsCountId, 0);
            _ritualStorageModel.SetProperty(CompletedRitualsCountId, completedCount + 1);
            _ritualStorageModel.SetProperty(ReceivedStageRewardsId, new List<string>(4));
        }

        // PORTED_RVA: 0x4f3d54c
        public void ResetCompletedCount()
        {
            _ritualStorageModel.SetProperty(CompletedRitualsCountId, 0);
        }

        // PORTED_RVA: 0x4f36a08
        public int GetCurrentCompletedStageIndex()
        {
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            int index = receivedRewards.Count - 1;
            return index < 0 ? 0 : index;
        }

        // PORTED_RVA: 0x4f3d228
        public int GetNextStageIndex()
        {
            int count = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId).Count;
            return count < 0 ? 0 : count;
        }

        // PORTED_RVA: 0x4f3c764
        public int GetDialogState()
        {
            int receivedCount = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId).Count;
            if (receivedCount >= ViewDescription.RitualStages.Count)
            {
                return 2;
            }

            return receivedCount > 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x4f3c8e0
        public string GetCurrentThreatId()
        {
            List<string> appliedThreats = _ritualStorageModel.PropertiesNode.GetStringList(AppliedThreatsId);
            return appliedThreats[appliedThreats.Count - 1];
        }

        // PORTED_RVA: 0x4f3d66c
        public void SetCurrentRewardAndActivateButton(string rewardId)
        {
            _currentSelectedReward = rewardId;
            if (GetNextStageIndex() < ViewDescription.RitualStages.Count)
            {
                _rightStageContainer.StartQuestButton.interactable = CheckStartButtonActive();
            }

            _ritualStorageModel.SetProperty(CurrentSelectedRewardId, _currentSelectedReward);
        }

        // PORTED_RVA: 0x4f3cbc4
        public int GetCurrentSelectedItemIndex()
        {
            if (string.IsNullOrEmpty(_currentSelectedReward))
            {
                return 0;
            }

            RitualInteractiveRewardController item = _rightStageContainer.ItemRewards.FirstOrDefault(item => item.Id == _currentSelectedReward);
            return item == null ? 0 : _rightStageContainer.ItemRewards.IndexOf(item);
        }

        // PORTED_RVA: 0x4f43fdc
        private bool CheckStartButtonActive()
        {
            if (_ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId).Count != 0)
            {
                return true;
            }

            double cost = GetStartStageCost();
            return _manager.Player.Resources[ViewDescription.CurrencyResourceId].GetAmount() >= cost;
        }

        // PORTED_RVA: 0x4f438dc
        private void ApplyThreats()
        {
            List<string> appliedThreats = _ritualStorageModel.PropertiesNode.GetStringList(AppliedThreatsId);
            foreach (string threatId in appliedThreats)
            {
                RitualThreatDescription threat = ViewDescription.Threats[threatId];
                if (threat.Requirement.Check(_manager.Player, RitualDialogController.GetArgs(_manager)))
                {
                    threat.Reward.Award(_manager.Player, RitualDialogController.GetArgs(_manager));
                }
            }
        }

        // PORTED_RVA: 0x4f43780
        private void AddSelectedRewardToModel()
        {
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            if (!string.IsNullOrEmpty(_currentSelectedReward))
            {
                receivedRewards.Add(_currentSelectedReward);
            }

            _ritualStorageModel.SetProperty(ReceivedStageRewardsId, receivedRewards);
        }

        // PORTED_RVA: 0x4f43610
        private void PayCurrencyResource(IResource currencyResource)
        {
            if (_ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId).Count != 0)
            {
                return;
            }

            double amount = currencyResource.GetAmount();
            double cost = GetStartStageCost();
            currencyResource.SetAmount(amount - cost);
        }

        // PORTED_RVA: 0x4f434c4
        private void SetupRightStage(IList<string> receivedRewards)
        {
            if (receivedRewards.Count >= ViewDescription.RitualStages.Count)
            {
                return;
            }

            SetupRewardedRightStage(receivedRewards);
        }

        // PORTED_RVA: 0x4f44360
        private void SetupRewardedRightStage(IList<string> receivedRewards)
        {
            int nextStageIndex = GetNextStageIndex();
            RitualStageDescription stage = ViewDescription.RitualStages[nextStageIndex];
            _currentSelectedReward = _ritualStorageModel.PropertiesNode.GetString(CurrentSelectedRewardId, "");
            SetupRightStageThreats(receivedRewards, stage);
            SetupRightStageRewards(stage, nextStageIndex);
            SetupRightStageStartButton(receivedRewards.Count);
        }

        // PORTED_RVA: 0x4f44910
        private void SetupRightStageStartButton(int receivedRewardsCount)
        {
            int cost = (int)Math.Round(GetStartStageCost());
            _rightStageContainer.StartQuestCostText.SetText(string.Format("{0: 0}", cost));
            _rightStageContainer.StartQuestButtonState.State = cost == 0 || receivedRewardsCount > 0 ? 1 : 0;
            _rightStageContainer.StartQuestButton.interactable = false;
        }

        // PORTED_RVA: 0x4f44184
        private double GetStartStageCost()
        {
            int completedCount = _ritualStorageModel.PropertiesNode.GetInt(CompletedRitualsCountId, 0);
            double cost = ViewDescription.DefaultCostAmount.Generate(_manager.Player, RitualDialogController.GetArgs(_manager));
            double modifier = ViewDescription.CostModifierPerCompleteAmount.Generate(_manager.Player, RitualDialogController.GetArgs(_manager));
            for (int i = 0; i < completedCount; i++)
            {
                cost *= modifier;
            }

            return cost;
        }

        // PORTED_RVA: 0x4f4465c
        private void SetupRightStageRewards(RitualStageDescription stage, int nextStageIndex)
        {
            List<string> currentOfferedRewards = _ritualStorageModel.PropertiesNode.GetStringList(CurrentOfferedRewardsId);
            if (CheckGenerateNewOfferedRewards(currentOfferedRewards, stage, nextStageIndex))
            {
                currentOfferedRewards = stage.GetRandomRewards(_manager.Player, RitualDialogController.GetArgs(_manager));
            }

            _ritualStorageModel.SetProperty(CurrentOfferedRewardsId, currentOfferedRewards);
            _ritualStorageModel.SetProperty(CurrentOfferedRewardsStageId, nextStageIndex);
            _rightStageContainer.DrawPoints(
                stage.ExperiencePointsRewardAmount.Generate(_manager.Player, RitualDialogController.GetArgs(_manager)),
                stage.BattlePassPointsRewardAmount.Generate(_manager.Player, RitualDialogController.GetArgs(_manager)));
            _rightStageContainer.SetupRewardItems(_manager, stage, currentOfferedRewards, true);
        }

        // PORTED_RVA: 0x4f44ab0
        private bool CheckGenerateNewOfferedRewards(IEnumerable<string> currentOfferedRewards, RitualStageDescription stage, int stageIndex)
        {
            int savedStageId = _ritualStorageModel.PropertiesNode.GetInt(CurrentOfferedRewardsStageId, -1);
            if (savedStageId != stageIndex)
            {
                return true;
            }

            return currentOfferedRewards.Any(rewardItemId => !stage.ItemRewards.ContainsKey(rewardItemId));
        }

        // PORTED_RVA: 0x4f44518
        private void SetupRightStageThreats(ICollection<string> receivedRewards, RitualStageDescription stage)
        {
            List<string> appliedThreats = _ritualStorageModel.PropertiesNode.GetStringList(AppliedThreatsId);
            if (CheckAddNewThreat(receivedRewards, appliedThreats))
            {
                appliedThreats.Add(stage.GetRandomThreat(_manager, ViewDescription));
            }

            _ritualStorageModel.SetProperty(AppliedThreatsId, appliedThreats);
            _rightStageContainer.SetupThreats(_manager, ViewDescription, appliedThreats);
        }

        // PORTED_RVA: 0x4f44bf4
        private static bool CheckAddNewThreat(ICollection<string> receivedRewards, ICollection appliedThreats)
        {
            return appliedThreats.Count <= receivedRewards.Count;
        }

        // PORTED_RVA: 0x4f43408
        private void SetupLeftStage(IList<string> receivedRewards)
        {
            if (receivedRewards.Count == 0)
            {
                return;
            }

            SetupRewardedLeftStage(receivedRewards);
        }

        // PORTED_RVA: 0x4f44d18
        private void SetupRewardedLeftStage(IList<string> receivedRewards)
        {
            RitualStageDescription stage = ViewDescription.RitualStages[GetCurrentCompletedStageIndex()];
            _leftStageContainer.GetRewardButton.interactable = stage.TakeButtonAvailabilityRequirement.Check(_manager.Player, RitualDialogController.GetArgs(_manager));
            _leftStageContainer.SetupRewardItemsFromMultipleStages(_manager, ViewDescription.RitualStages, receivedRewards, false);
            _leftStageContainer.DrawReceivedPoints(_manager, ViewDescription, receivedRewards);
        }

        // PORTED_RVA: 0x4f36a84
        public IList<IReward> GetCurrentReceivedRewards()
        {
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            List<IReward> rewards = new List<IReward>(receivedRewards.Count);
            for (int i = 0; i < receivedRewards.Count; i++)
            {
                rewards.Add(ViewDescription.RitualStages[i].ItemRewards[receivedRewards[i]].Reward);
            }

            return rewards;
        }

        // PORTED_RVA: 0x4f3a2c4
        public IList<IReward> GetCurrentGradeRewards()
        {
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            List<IReward> rewards = new List<IReward>(receivedRewards.Count);
            for (int i = 0; i < receivedRewards.Count; i++)
            {
                rewards.Add(ViewDescription.RitualStages[i].ItemRewards[receivedRewards[i]].GradeReward);
            }

            return rewards;
        }

        // PORTED_RVA: 0x4f43c70
        private void AwardReceivedRewards()
        {
            List<string> receivedRewards = _ritualStorageModel.PropertiesNode.GetStringList(ReceivedStageRewardsId);
            for (int i = 0; i < receivedRewards.Count; i++)
            {
                ViewDescription.RitualStages[i].ItemRewards[receivedRewards[i]].Reward.Award(_manager.Player, RitualDialogController.GetArgs(_manager));
            }
        }

        // PORTED_RVA: 0x4f3e21c
        public void DisposeViewItems()
        {
            _rightStageContainer.DisposeItems();
            _leftStageContainer.DisposeItems();
        }
    }
}
