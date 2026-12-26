// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.ProgressPanel
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Rooms;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class ProgressPanel : ControllerBase
    {
        [SerializeField]
        private ProgressPanelContainer _container;
        private GameManager _manager;
        private FurnitureSpecializationDescription _description;
        private IRoom _room;
        private const string _allRewardsDialogId = "furniture_specialization_all_rewards_dialog";

        // PORTED_RVA: 0x517a768
        public void Init(GameManager gameManager, FurnitureSpecializationDescription description, IRoom room)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = gameManager;
            _description = description;
            _room = room;
            int level = _room.GetRoomInfo().Item2;
            SetConditions(level);
            SetRewards(level);
            _container.RewardsButton.onClick.AddListener(OnRewardsButtonClicked);
        }

        // PORTED_RVA: 0x517bd6c
        private void SetConditions(int level)
        {
            bool hasLevel = _description.Conditions.ContainsKey(level);
            if (!hasLevel)
            {
                level--;
            }
            if (!_description.Conditions.ContainsKey(level))
            {
                return;
            }
            SetConditionsForLvl(_description.Conditions[level], !hasLevel);
        }

        // PORTED_RVA: 0x517c26c
        private void SetConditionsForLvl(IList<FurnitureSpecializationConditionDescription> conditionsForLvl, bool isMaxLevelUpped)
        {
            int i = 0;
            for (; i < conditionsForLvl.Count; i++)
            {
                _container.Conditions[i].Init(_manager, _room);
                _container.Conditions[i].Show(conditionsForLvl[i], !isMaxLevelUpped);
            }
            for (; i < _container.Conditions.Count; i++)
            {
                _container.Conditions[i].Init(_manager, _room);
                _container.Conditions[i].Hide();
            }
        }

        // PORTED_RVA: 0x517bf34
        private void SetRewards(int level)
        {
            bool hasRewards = _description.Rewards.ContainsKey(level);
            _container.SetState(hasRewards ? 0 : 1);
            if (!hasRewards)
            {
                return;
            }
            IList<FurnitureSpecializationRewardDescription> rewards = _description.Rewards[level];
            int i = 0;
            for (; i < rewards.Count; i++)
            {
                _container.Rewards[i].Init(_manager);
                _container.Rewards[i].Show(rewards[i]);
            }
            for (; i < _container.Rewards.Count; i++)
            {
                _container.Rewards[i].Init(_manager);
                _container.Rewards[i].Hide();
            }
        }

        // PORTED_RVA: 0x517c4bc
        private void OnRewardsButtonClicked()
        {
            if (_description == null)
            {
                return;
            }
            FurnitureSpecializationAllRewardsDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<FurnitureSpecializationAllRewardsDialog>(_allRewardsDialogId);
            dialog.Setup(_manager, _description, _room);
            dialog.Show();
        }

        // PORTED_RVA: 0x517c570
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            foreach (FurnitureSpecializationConditionController condition in _container.Conditions)
            {
                condition.Dispose();
            }
            foreach (FurnitureSpecializationRewardController reward in _container.Rewards)
            {
                reward.Dispose();
            }
            _container.RewardsButton.onClick.RemoveListener(OnRewardsButtonClicked);
        }

        // PORTED_RVA: 0x517c84c
        public ProgressPanel()
        {
        }
    }
}
