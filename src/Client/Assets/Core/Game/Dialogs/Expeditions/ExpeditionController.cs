// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription _description;
        private global::Models.Model.Battler.BattlerData.IBattlerModel _battlerModel;
        private global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription _currentMissionDescription;
        // PORTED_RVA: 0x51851f0
        public global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription Description => _description;

        // PORTED_RVA: 0x51851f8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription description)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _battlerModel = _manager.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.Rewards)
            {
                reward.Init(_manager);
            }
        }

        // PORTED_RVA: 0x518557c
        public void Show()
        {
            string currentMissionId = _description.GetCurrentMissionId(_battlerModel);
            int state = _description.IsLastMissionsCompleted(_battlerModel)
                ? 2
                : (_description.ShowRequirement.Check(_manager.Player) ? 1 : 0);
            _container.SetActive(true);
            _container.SetState(state);
            _container.SetExpeditionLabel(_description.ExpeditionLabelTerm);
            _container.SetExpeditionDescription(_description.ExpeditionDescriptionTerm);
            _container.SetBlockedLabel(_description.ExpeditionBlockedTerm);
            _container.SetExpeditionImage(_manager.LoadManager.GetSprite(_description.ExpeditionImage));
            SetMissionsCount(_description.SequenceId, currentMissionId);
            ShowMission(currentMissionId);
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x5186548
        public void ShowSelectedMission(global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController expeditionMissionController)
        {
            if (expeditionMissionController == null)
            {
                return;
            }

            ShowMission(expeditionMissionController.Description.Id);
        }

        // PORTED_RVA: 0x5186468
        private void ShowMission(string descriptionId)
        {
            if (!_manager.References.BattlerMissions.TryGetValue(descriptionId, out global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription missionDesc))
            {
                return;
            }

            _currentMissionDescription = missionDesc;
            global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward = _currentMissionDescription.IsRegular
                ? _currentMissionDescription.RegularReward
                : _currentMissionDescription.CompleteReward;
            SetRewards(reward, IsClaimed(descriptionId, _currentMissionDescription.IsRegular), _currentMissionDescription.IsRegular);
        }

        // PORTED_RVA: 0x518664c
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

        // PORTED_RVA: 0x51868c0
        private void SetRewards(global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward, bool isClaimed, bool isRegular)
        {
            global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> info =
                global::System.Linq.Enumerable.ToList(reward.GetInfo(_manager));
            int count = global::System.Math.Min(_container.Rewards.Count, info.Count);
            int i = 0;
            for (; i < count; i++)
            {
                _container.Rewards[i].Show(info[i], isClaimed, isRegular);
            }

            for (; i < _container.Rewards.Count; i++)
            {
                _container.Rewards[i].Hide();
            }
        }

        // PORTED_RVA: 0x5186250
        private void SetMissionsCount(string sequenceId, string currentMissionId)
        {
            if (!global::Models.Model.Battler.BattlerData.BattlerMissionSequenceDescription.Enum.TryFromId(
                sequenceId,
                out global::Models.Model.Battler.BattlerData.BattlerMissionSequenceDescription sequence))
            {
                return;
            }

            int total = global::System.Linq.Enumerable.Count(sequence.Missions);
            int current = _description.IsLastMissionsCompleted(_battlerModel)
                ? total
                : global::System.Linq.Enumerable.Count(
                    global::System.Linq.Enumerable.TakeWhile(sequence.Missions, missionDescription => !missionDescription.Id.Equals(currentMissionId)));
            _container.SetMissionsAmount(current, total);
        }

        // PORTED_RVA: 0x5186e38
        private void OnSecondRateTick()
        {
            if (!InitedController || _currentMissionDescription == null)
            {
                return;
            }

            bool claimed = IsClaimed(_currentMissionDescription.Id, _currentMissionDescription.IsRegular);
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.Rewards)
            {
                reward.UpdateState(claimed);
            }
        }

        // PORTED_RVA: 0x5187004
        public void Hide()
        {
            _container.SetActive(false);
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x51870b4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardController reward in _container.Rewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x5187270
        public ExpeditionController() { }
    }
}
