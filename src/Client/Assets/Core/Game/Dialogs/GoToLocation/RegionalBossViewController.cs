// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.RegionalBossViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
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
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class RegionalBossViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;
        private readonly LocationBossEncounterContainer _bossEncounterContainer;
        private readonly LocationRewardsController _locationRewardsController;
        private readonly Selection<MapPoint> _mapPointSelection;
        private TimerViewController _endOfCycleTimerController;

        // PORTED_RVA: 0x5003e10
        public RegionalBossViewController(
            GameManager manager,
            Selection<MapPoint> mapPointSelection,
            LocationBossEncounterContainer bossEncounterContainer,
            LocationRewardsController locationRewardsController)
        {
            _manager = manager;
            _regionalEncountersModelProvider = manager.Player.RegionalEncountersModelProvider;
            _mapPointSelection = mapPointSelection;
            _bossEncounterContainer = bossEncounterContainer;
            _locationRewardsController = locationRewardsController;
        }

        // PORTED_RVA: 0x500a21c
        protected override void OnActivate()
        {
            UpdateByModel(_mapPointSelection.Item);
            Attach();
        }

        // PORTED_RVA: 0x500a460
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x5005e38
        public void OnHidden()
        {
            DisposeEndOfCycleTimer();
        }

        // PORTED_RVA: 0x500a34c
        private void Attach()
        {
            _mapPointSelection.Selected += OnMapPointSelected;
            _regionalEncountersModelProvider.Changed += OnRegionalModelChanged;
        }

        // PORTED_RVA: 0x500a464
        private void Detach()
        {
            _mapPointSelection.Selected -= OnMapPointSelected;
            _regionalEncountersModelProvider.Changed -= OnRegionalModelChanged;
            DisposeEndOfCycleTimer();
        }

        // PORTED_RVA: 0x500a5c4
        private void OnMapPointSelected(Selection<MapPoint> self, MapPoint oldItem, MapPoint newItem)
        {
            UpdateByModel(newItem);
        }

        // PORTED_RVA: 0x500a610
        private void OnRegionalModelChanged()
        {
            UpdateByModel(_mapPointSelection.Item);
        }

        // PORTED_RVA: 0x500a270
        private void UpdateByModel(MapPoint mapPoint)
        {
            if (mapPoint == null)
            {
                return;
            }
            if (_regionalEncountersModelProvider.TryGetAvailableModelByLocation(mapPoint.Description.Id, RegionalEncountersModelProvider.Filter.ActiveBoss, out RegionalEncountersModel model, out string _) && model.Description.BossStage != null)
            {
                UpdateBossEncounterData(model);
                UpdateEndOfCycleTimer(model);
                _bossEncounterContainer.SetActive(true);
            }
            else
            {
                _bossEncounterContainer.SetActive(false);
                _locationRewardsController.DrawBossRewards(null, false);
                DisposeEndOfCycleTimer();
            }
        }

        // PORTED_RVA: 0x500a6a0
        private void UpdateBossEncounterData(RegionalEncountersModel model)
        {
            BossStageDescription bossStage = model.Description.BossStage;
            ValueTuple<int, int> points = model.BossPointsInCycle;
            string progressText = string.Format("{0}/{1}", points.Item1, points.Item2);
            Sprite bossIcon = _manager.LoadManager.GetSprite(bossStage.BossIcon);
            Sprite pointsIcon = _manager.LoadManager.GetSprite(model.Description.EncountersStage.BossPointsIcon);
            string bossDesc = LocalizationManager.GetTermTranslation(bossStage.BossDescription);
            LocationBossEncounterContainer.BossCountState countState =
                model.CurrentBossState != RegionalEncountersModel.BossState.Locked && model.EndOfCycleTimer != null
                    ? LocationBossEncounterContainer.BossCountState.Enabled
                    : LocationBossEncounterContainer.BossCountState.Disabled;
            IQuestInfo questInfo = _manager.Player.QuestsCollection.GetQuestInfo(bossStage.Quest);
            string progressDescTerm = model.CurrentBossState switch
            {
                RegionalEncountersModel.BossState.Locked => bossStage.LockedBossStateTerm,
                RegionalEncountersModel.BossState.Unlocked => questInfo.GetPriorityTaskInfo().Description.Title,
                RegionalEncountersModel.BossState.Killed => bossStage.KilledBossStateTerm,
                _ => throw new ArgumentOutOfRangeException(),
            };
            string progressDesc = LocalizationManager.GetTermTranslation(progressDescTerm);
            IEnumerable<SingleRewardInfo> bossKillRewards = GetBossKillRewards(model, questInfo);
            _bossEncounterContainer.UpdateBossData(
                model.CurrentBossState,
                countState,
                bossIcon,
                bossDesc,
                progressText,
                pointsIcon,
                progressDesc,
                (float)points.Item1 / points.Item2);
            _locationRewardsController.DrawBossRewards(bossKillRewards, !model.IsBossKilled);
        }

        // PORTED_RVA: 0x500ae24
        private IEnumerable<SingleRewardInfo> GetBossKillRewards(RegionalEncountersModel model, IQuestInfo questInfo)
        {
            if (model.Description.BossStage.TryGetAdditionalResourceRewardInfo(out SingleRewardInfo additionalReward))
            {
                yield return additionalReward;
            }
            foreach (SingleRewardInfo rewardInfo in RewardInfoCalculator.GetInfo(questInfo.Description.CompleteReward.AsRewardInfo(_manager), false))
            {
                yield return rewardInfo;
            }
        }

        // PORTED_RVA: 0x500ab04
        private void UpdateEndOfCycleTimer(RegionalEncountersModel model)
        {
            if (model.EndOfCycleTimer == null || !model.IsBossAccessUnlocked)
            {
                DisposeEndOfCycleTimer();
                return;
            }
            IEndOfCycleLocalTimerDurationDescription timerDuration = model.Description.BossStage.EndOfCycleLocalTimerDuration;
            string bodyTerm = !model.IsBossKilled ? timerDuration.BodyTerm : timerDuration.AfterBossKillBodyTerm;
            DescriptiveTimerViewFormatter formatter = new DescriptiveTimerViewFormatter(bodyTerm, new SimpleTimerViewFormatter());
            if (_endOfCycleTimerController != null)
            {
                _endOfCycleTimerController.SetFormatter(formatter);
                return;
            }
            _endOfCycleTimerController = new TimerViewController(
                _manager,
                new LocalTimer(model.EndOfCycleTimer),
                _bossEncounterContainer.EndOfCycleTimerView,
                formatter,
                timerDuration.CompletionTerm,
                false);
            _endOfCycleTimerController.Activate();
        }

        // PORTED_RVA: 0x500a598
        private void DisposeEndOfCycleTimer()
        {
            _endOfCycleTimerController?.Deactivate();
            _endOfCycleTimerController = null;
        }
    }
}
