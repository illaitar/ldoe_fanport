// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardCellsGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationRewardCellsGroup : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ReputationRewardCellsGroupContainer _container;
        private readonly ReputationGroupRewardInfo _groupRewardInfo;
        private List<(ReputationRewardCell, RectTransform)> _occupiedRewardCells;

        // PORTED_RVA: 0x4f4fdf4
        public RewardProgressAnimationContainer RewardProgressAnimationContainer => _container.RewardProgressAnimationContainer;

        // PORTED_RVA: 0x4f6111c
        public ReputationGroupRewardInfo GroupRewardInfo => _groupRewardInfo;

        // PORTED_RVA: 0x4f61130
        public IReadOnlyList<(ReputationRewardCell, RectTransform)> OccupiedRewardCells => _occupiedRewardCells;

        // PORTED_RVA: 0x4f61138
        public ReputationRewardCellsGroup(
            GameManager manager,
            ReputationRewardCellsGroupContainer container,
            ReputationGroupRewardInfo groupRewardInfo)
        {
            _manager = manager;
            _container = container;
            _groupRewardInfo = groupRewardInfo;
        }

        // PORTED_RVA: 0x4f611a4
        protected override void OnActivate()
        {
            _container.SetRewardType(_groupRewardInfo.RewardType);
            IReadOnlyList<(ReputationRewardCell, SingleRewardInfo)> availableCells = _container.GetFirstAvailableCells(_groupRewardInfo.RewardInfos);
            _occupiedRewardCells = new List<(ReputationRewardCell, RectTransform)>(availableCells.Count);
            foreach ((ReputationRewardCell cell, SingleRewardInfo rewardInfo) in availableCells)
            {
                cell.Init(_manager, rewardInfo);
                cell.Setup(_groupRewardInfo.RewardType);
                cell.Draw();
                _occupiedRewardCells.Add((cell, cell.transform as RectTransform));
            }
        }

        // PORTED_RVA: 0x4f6190c
        public void Setup(ReputationRewardLockState lockState)
        {
            _container.SetLevel(_groupRewardInfo.LevelIndex);
            SetState(lockState);
        }

        // PORTED_RVA: 0x4f61988
        public void SetState(ReputationRewardLockState lockState)
        {
            _container.SetLockState(lockState);
            _container.SetPremiumState(lockState != ReputationRewardLockState.PremiumLocked && _groupRewardInfo.IsPremium
                ? ReputationRewardPremiumState.Enabled
                : ReputationRewardPremiumState.Disabled);
            foreach ((ReputationRewardCell cell, _) in _occupiedRewardCells)
            {
                cell.UpdateStates(lockState);
            }
        }

        // PORTED_RVA: 0x4f528a8
        public void PlayRewardCellAnimation(int rewardIndex, RewardCellAnimationType animationType)
        {
            if (_inited)
            {
                _occupiedRewardCells[rewardIndex].Item1.PlayAnimation(animationType);
            }
        }

        // PORTED_RVA: 0x4f61b4c
        protected override void OnDeactivate()
        {
            foreach ((ReputationRewardCell cell, _) in _occupiedRewardCells)
            {
                cell.Dispose();
            }
            _occupiedRewardCells.Clear();
        }
    }
}
