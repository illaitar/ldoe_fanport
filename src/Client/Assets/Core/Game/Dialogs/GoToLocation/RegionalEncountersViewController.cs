// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.RegionalEncountersViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class RegionalEncountersViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;
        private readonly LocationEncounterContainer _encounterContainer;
        private readonly LocationRewardsController _locationRewardsController;
        private readonly Selection<MapPoint> _mapPointSelection;
        private TimerViewController _nextEncountersResetTimerController;

        // PORTED_RVA: 0x5003eac
        public RegionalEncountersViewController(
            GameManager manager,
            Selection<MapPoint> mapPointSelection,
            LocationEncounterContainer encounterContainer,
            LocationRewardsController locationRewardsController)
        {
            _manager = manager;
            _regionalEncountersModelProvider = manager.Player.RegionalEncountersModelProvider;
            _mapPointSelection = mapPointSelection;
            _encounterContainer = encounterContainer;
            _locationRewardsController = locationRewardsController;
        }

        // PORTED_RVA: 0x500b51c
        protected override void OnActivate()
        {
            UpdateByModel(_mapPointSelection.Item);
            Attach();
        }

        // PORTED_RVA: 0x500b74c
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5005e3c
        public void OnHidden()
        {
            DisposeNextEncountersResetTimer();
        }

        // PORTED_RVA: 0x500b638
        private void Attach()
        {
            _mapPointSelection.Selected += OnMapPointSelected;
            _regionalEncountersModelProvider.Changed += OnRegionalModelChanged;
        }

        // PORTED_RVA: 0x500b750
        private void Detach()
        {
            _mapPointSelection.Selected -= OnMapPointSelected;
            _regionalEncountersModelProvider.Changed -= OnRegionalModelChanged;
            DisposeNextEncountersResetTimer();
        }

        // PORTED_RVA: 0x500b8b0
        private void OnMapPointSelected(Selection<MapPoint> self, MapPoint oldItem, MapPoint newItem)
        {
            UpdateByModel(newItem);
        }

        // PORTED_RVA: 0x500b8fc
        private void OnRegionalModelChanged()
        {
            UpdateByModel(_mapPointSelection.Item);
        }

        // PORTED_RVA: 0x500b570
        private void UpdateByModel(MapPoint mapPoint)
        {
            if (mapPoint == null)
            {
                return;
            }
            string locationId = mapPoint.Description.Id;
            if (_regionalEncountersModelProvider.TryGetAvailableModelByLocation(locationId, RegionalEncountersModelProvider.Filter.ActiveEncounter, out RegionalEncountersModel model, out string _))
            {
                UpdateRegionalEncountersData(model, locationId);
                UpdateNextEncountersResetTimer(model);
                _encounterContainer.SetActive(true);
                _encounterContainer.RebuildLayout();
            }
            else
            {
                _encounterContainer.SetActive(false);
                _locationRewardsController.DrawEncounterRewards(null, null);
                DisposeNextEncountersResetTimer();
            }
        }

        // PORTED_RVA: 0x500b948
        private void UpdateRegionalEncountersData(RegionalEncountersModel regionalEncountersModel, string mapPointId)
        {
            string questId = regionalEncountersModel.ActiveEncounters[mapPointId];
            IQuestInfo questInfo = _manager.Player.QuestsCollection.GetQuestInfo(questId);
            if (questInfo == null)
            {
                return;
            }
            ValueTuple<string, string> taskData = GetFirstActiveEncounterTaskData(questInfo);
            string questName = LocalizationManager.GetTermTranslation(questInfo.Description.QuestName);
            _encounterContainer.UpdateQuestData(questName, string.Format("{0} {1}", taskData.Item1, taskData.Item2));
            IEnumerable<SingleRewardInfo> completeRewards = GetEncounterCompleteRewards(regionalEncountersModel, questInfo);
            IEnumerable<SingleRewardInfo> requiredEquipment = RewardInfoCalculator.GetInfo(questInfo.Description.RequiredEquipStacks.AsRewardInfo(_manager), false);
            _locationRewardsController.DrawEncounterRewards(completeRewards, requiredEquipment);
        }

        // PORTED_RVA: 0x500c060
        private IEnumerable<SingleRewardInfo> GetEncounterCompleteRewards(RegionalEncountersModel model, IQuestInfo questInfo)
        {
            if (model.TryGetBossPointsRewardInfo(questInfo.Id, out SingleRewardInfo bossPointsReward))
            {
                yield return bossPointsReward;
            }
            if (model.Description.EncountersStage.TryGetAdditionalResourceRewardInfo(questInfo.Id, out SingleRewardInfo additionalReward))
            {
                yield return additionalReward;
            }
            foreach (SingleRewardInfo rewardInfo in RewardInfoCalculator.GetInfo(questInfo.Description.CompleteReward.AsRewardInfo(_manager), false))
            {
                yield return rewardInfo;
            }
        }

        // PORTED_RVA: 0x500bcb0
        private void UpdateNextEncountersResetTimer(RegionalEncountersModel model)
        {
            if (model.NextEncountersResetTimer == null)
            {
                DisposeNextEncountersResetTimer();
                return;
            }
            if (_nextEncountersResetTimerController != null)
            {
                return;
            }
            DescriptiveTimerViewFormatter formatter = new DescriptiveTimerViewFormatter(
                model.Description.EncountersStage.EncountersResetTimerBodyTerm,
                new SimpleTimerViewFormatter());
            _nextEncountersResetTimerController = new TimerViewController(
                _manager,
                new GlobalTimer(model.NextEncountersResetTimer),
                _encounterContainer.NextEncountersResetTimerView,
                formatter,
                null,
                false);
            _nextEncountersResetTimerController.Activate();
        }

        // PORTED_RVA: 0x500be5c
        private static ValueTuple<string, string> GetFirstActiveEncounterTaskData(IQuestInfo questInfo)
        {
            ITaskInfo taskInfo = questInfo.GetAllTaskInfo().FirstOrDefault(x => x.State != TaskState.Completed && x.State != TaskState.Failed);
            if (taskInfo == null)
            {
                return new ValueTuple<string, string>(string.Empty, string.Empty);
            }
            return GetTaskDataTexts(taskInfo);
        }

        // PORTED_RVA: 0x500c144
        private static ValueTuple<string, string> GetTaskDataTexts(ITaskInfo taskInfo)
        {
            int completeAmount = taskInfo.Description.CompleteAmount.GetValue();
            string counterText = completeAmount > 0
                ? string.Format("{0}/{1}", taskInfo.TaskCounter, completeAmount)
                : string.Empty;
            return new ValueTuple<string, string>(taskInfo.Description.Title, counterText);
        }

        // PORTED_RVA: 0x500b884
        private void DisposeNextEncountersResetTimer()
        {
            _nextEncountersResetTimerController?.Deactivate();
            _nextEncountersResetTimerController = null;
        }
    }
}
