// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardsInfoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionRewardsInfoDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardsInfoDialogContainer _container;
        private global::Models.Model.Battler.BattlerData.IBattlerModel _battlerModel;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsDescription _description;
        private global::UnityEngine.GameObject _expeditionRewardPrefab;
        private global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription> _battlerMissionsDescription;
        // PORTED_RVA: 0x5188d00
        protected override void OnInit()
        {
            base.OnInit();
            _battlerModel = _manager.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
            _description = _manager.References.Modes.Expeditions;
            _expeditionRewardPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other)
                .Get<global::UnityEngine.GameObject>("prefab_ExpeditionRewardChest");
            _battlerMissionsDescription = _manager.References.BattlerMissions;
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.CurrentRewards)
            {
                reward.Init(_manager);
            }
        }

        // PORTED_RVA: 0x51890a0
        protected override void OnShow()
        {
            base.OnShow();
            _container.SetLabel(_description.RewardsInfoDialogDescription.Label);
            _container.SetTips(_description.RewardsInfoDialogDescription.TipsTerm);
            _container.SetCharacterSpeech(global::I2.Loc.LocalizationManager.GetTermTranslation(_description.RewardsInfoDialogDescription.CharacterSpeechTerm, true));
            _container.SetTimerLabel(_description.RewardsInfoDialogDescription.TimerLabel);
            (bool isTimerActive, double timerTime) = _battlerModel.GetTimerInfo();
            _container.SetExpeditionTimer(isTimerActive, timerTime);
            _container.TakeRewardsButton.interactable = !isTimerActive;
            SetRewards();
            Attach();
        }

        // PORTED_RVA: 0x5189424
        private void Attach()
        {
            _battlerModel.Updated += OnBattleModelOnUpdated;
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            _container.TakeRewardsButton.onClick.AddListener(OnTakeRewardsButtonClick);
            _manager.EntityContext.GlobalTimersModelView.AddCompletionCallback(_description.SyncGlobalTimerId, OnGlobalTimerCompleted);
        }

        // PORTED_RVA: 0x5189658
        private void Detach()
        {
            _battlerModel.Updated -= OnBattleModelOnUpdated;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _container.TakeRewardsButton.onClick.RemoveListener(OnTakeRewardsButtonClick);
            _manager.EntityContext.GlobalTimersModelView.RemoveCompletionCallback(_description.SyncGlobalTimerId, OnGlobalTimerCompleted);
        }

        // PORTED_RVA: 0x5189890
        private void OnBattleModelOnUpdated()
        {
            _manager.Player.BattlerBattlerMissionModels.SyncMissionsRewards();
        }

        // PORTED_RVA: 0x51898c0
        private void OnSecondRateTick()
        {
            (bool isTimerActive, double timerTime) = _battlerModel.GetTimerInfo();
            _container.SetExpeditionTimer(isTimerActive, timerTime);
            _container.TakeRewardsButton.interactable = !isTimerActive;
        }

        // PORTED_RVA: 0x518999c
        private void OnGlobalTimerCompleted()
        {
            UpdateCurrentRewards(false);
        }

        // PORTED_RVA: 0x5189ae8
        private void OnTakeRewardsButtonClick()
        {
            ClaimClientRewards();
        }

        // PORTED_RVA: 0x51893b0
        private void SetRewards()
        {
            global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo> regularRewards = GetRewardsData().Item1;
            if (regularRewards.Count > 0)
            {
                SetExpeditionRewards(_container.CurrentRewards, regularRewards, _container.CurrentRewardsRoot);
            }
        }

        // PORTED_RVA: 0x5189b94
        private global::System.ValueTuple<global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo>, global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo>> GetRewardsData()
        {
            var regularRewards = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo>();
            var lockedRewards = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo>();
            foreach (global::Models.Model.Battler.Missions.BattlerMissionDescription missionDesc in global::Models.Model.Battler.Missions.BattlerMissionDescription.Enum)
            {
                if (!_battlerMissionsDescription.TryGetValue(missionDesc.Id, out global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription clientDesc) || !clientDesc.IsRegular)
                {
                    continue;
                }

                global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                    _battlerModel.Get(missionDesc.Id);
                if (mission.IsRight && mission.AsRight.IsOnceCompleted)
                {
                    bool isClaimed = IsClaimed(mission.AsRight.Id, clientDesc.IsRegular);
                    foreach (global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo rewardInfo in clientDesc.RegularReward.GetInfo(_manager))
                    {
                        regularRewards.Add(new global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo(rewardInfo, isClaimed));
                    }
                }
                else
                {
                    foreach (global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo rewardInfo in clientDesc.RegularReward.GetInfo(_manager))
                    {
                        lockedRewards.Add(new global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo(rewardInfo, false));
                    }
                }
            }

            return (regularRewards, lockedRewards);
        }

        // PORTED_RVA: 0x518ac2c
        private void SetExpeditionRewards(
            global::System.Collections.Generic.IList<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> rewards,
            global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo> unsortedRewards,
            global::UnityEngine.RectTransform root)
        {
            var merged = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo>();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo reward in unsortedRewards)
            {
                if (merged.TryGetValue(reward.SingleRewardInfo.Id, out global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo existing))
                {
                    existing.SingleRewardInfo.AddAmount(reward.SingleRewardInfo.Amount);
                    existing.SingleRewardInfo.SetWeight(global::System.Math.Max(existing.SingleRewardInfo.Weight, reward.SingleRewardInfo.Weight));
                }
                else
                {
                    merged.Add(reward.SingleRewardInfo.Id, reward);
                }
            }

            global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo> sorted =
                global::System.Linq.Enumerable.ToList(
                    global::System.Linq.Enumerable.OrderByDescending(merged.Values, p => p.SingleRewardInfo.Weight));
            bool isClaimed = _battlerModel.GetTimerInfo().Item1;
            int minCount = global::System.Math.Min(rewards.Count, sorted.Count);
            int i = 0;
            for (; i < minCount; i++)
            {
                rewards[i].Show(sorted[i].SingleRewardInfo, isClaimed, false);
            }

            for (int j = minCount; j < rewards.Count; j++)
            {
                rewards[j].Hide();
            }

            AddNewExpeditionRewards(sorted, minCount, root, rewards, isClaimed);
        }

        // PORTED_RVA: 0x518b6bc
        private void AddNewExpeditionRewards(
            global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardInfo> rewardsDescriptions,
            int startCount,
            global::UnityEngine.RectTransform root,
            global::System.Collections.Generic.ICollection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController> rewards,
            bool isClaimedRewards)
        {
            for (int i = startCount; i < rewardsDescriptions.Count; i++)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController controller =
                    global::UnityEngine.Object.Instantiate(_expeditionRewardPrefab, root).GetComponent<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController>();
                controller.Init(_manager);
                controller.Show(rewardsDescriptions[i].SingleRewardInfo, isClaimedRewards, false);
                rewards.Add(controller);
            }
        }

        // PORTED_RVA: 0x5189aec
        private async void ClaimClientRewards()
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result =
                await global::Assets.Core.Models.NewMercenaries.MercenariesSender.ClaimRegularRewards(_manager.Player);
            if (result.IsLeft)
            {
                return;
            }

            foreach (global::Framework.Legacy.Core.Value.IValue item in result.AsRight.AsList())
            {
                if (_battlerMissionsDescription.TryGetValue(item.AsString(), out global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription missionDesc))
                {
                    _manager.Player.BattlerBattlerMissionModels.TryAwardRegularMission(missionDesc);
                }
            }

            UpdateCurrentRewards(true);
            _description.RewardsInfoDialogDescription.TakeButtonReward.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x518b448
        private bool IsClaimed(string missionId, bool isRegular)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                _battlerModel.Get(missionId);
            if (mission.IsLeft)
            {
                return false;
            }

            return isRegular ? mission.AsRight.IsRewardClaimed : mission.AsRight.IsOnceCompleted;
        }

        // PORTED_RVA: 0x51899a4
        private void UpdateCurrentRewards(bool isClaimed)
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.CurrentRewards)
            {
                reward.UpdateState(isClaimed);
            }
        }

        // PORTED_RVA: 0x518b91c
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
        }

        // PORTED_RVA: 0x518b938
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x518b948
        protected override void OnDispose()
        {
            Detach();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.CurrentRewards)
            {
                reward.Dispose();
            }

            base.OnDispose();
        }

        // PORTED_RVA: 0x518baa0
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x518bb34
        public ExpeditionRewardsInfoDialog() { }
    }
}
