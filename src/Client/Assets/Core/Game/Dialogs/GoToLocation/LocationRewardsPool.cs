// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationRewardsPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationRewardsPool : BaseCoreController
    {
        private readonly Stack<RewardCell> _guaranteedCellsStack = new Stack<RewardCell>();
        private readonly Stack<RewardCell> _optionalCellsStack = new Stack<RewardCell>();
        private readonly Stack<RewardCell> _encountersQuestCellsStack = new Stack<RewardCell>();
        private readonly Stack<RewardCell> _encountersRequiredEquipmentCellsStack = new Stack<RewardCell>();
        private readonly Stack<RewardCell> _encountersBossCellsStack = new Stack<RewardCell>();
        private readonly Func<RewardCell, LocationRewardsContainer.RewardsType, RewardCell> _buildCellFactory;
        private readonly Action<RewardCell> _destroyCellAction;
        private readonly RewardCell _originalPrefab;

        // PORTED_RVA: 0x50072f8
        public LocationRewardsPool(
            Func<RewardCell, LocationRewardsContainer.RewardsType, RewardCell> buildCellFactory,
            Action<RewardCell> destroyCellAction,
            RewardCell originalPrefab)
        {
            _buildCellFactory = buildCellFactory;
            _destroyCellAction = destroyCellAction;
            _originalPrefab = originalPrefab;
        }

        // PORTED_RVA: 0x5009d44
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x50074b0
        public void WarmUp()
        {
            FillPool(15, LocationRewardsContainer.RewardsType.Guaranteed);
            FillPool(50, LocationRewardsContainer.RewardsType.Optional);
            FillPool(10, LocationRewardsContainer.RewardsType.EncounterCompletion);
            FillPool(10, LocationRewardsContainer.RewardsType.RequiredEquipment);
            FillPool(10, LocationRewardsContainer.RewardsType.BossKill);
        }

        // PORTED_RVA: 0x5009d48
        private void FillPool(int amount, LocationRewardsContainer.RewardsType rewardType)
        {
            RewardCell[] buffer = new RewardCell[amount];
            for (int i = 0; i < amount; i++)
            {
                RewardCell cell = GetFromPool(rewardType);
                buffer[i] = cell;
                cell.Hide();
            }
            for (int i = 0; i < amount; i++)
            {
                ReturnToPool(buffer[i], rewardType);
            }
        }

        // PORTED_RVA: 0x5009ab0
        public RewardCell GetFromPool(LocationRewardsContainer.RewardsType rewardsType)
        {
            Stack<RewardCell> stack = rewardsType switch
            {
                LocationRewardsContainer.RewardsType.Guaranteed => _guaranteedCellsStack,
                LocationRewardsContainer.RewardsType.Optional => _optionalCellsStack,
                LocationRewardsContainer.RewardsType.EncounterCompletion => _encountersQuestCellsStack,
                LocationRewardsContainer.RewardsType.BossKill => _encountersBossCellsStack,
                _ => _encountersRequiredEquipmentCellsStack,
            };
            if (stack.Count > 0)
            {
                return stack.Pop();
            }
            return _buildCellFactory(_originalPrefab, rewardsType);
        }

        // PORTED_RVA: 0x5008cc8
        public void ReturnToPool(RewardCell item, LocationRewardsContainer.RewardsType rewardsType)
        {
            Stack<RewardCell> stack = rewardsType switch
            {
                LocationRewardsContainer.RewardsType.Guaranteed => _guaranteedCellsStack,
                LocationRewardsContainer.RewardsType.Optional => _optionalCellsStack,
                LocationRewardsContainer.RewardsType.EncounterCompletion => _encountersQuestCellsStack,
                LocationRewardsContainer.RewardsType.BossKill => _encountersBossCellsStack,
                _ => _encountersRequiredEquipmentCellsStack,
            };
            stack.Push(item);
        }

        // PORTED_RVA: 0x5009e88
        protected override void OnDeactivate()
        {
            foreach (RewardCell cell in _guaranteedCellsStack
                .Union(_optionalCellsStack)
                .Union(_optionalCellsStack)
                .Union(_encountersQuestCellsStack)
                .Union(_encountersBossCellsStack))
            {
                cell.Hide();
                _destroyCellAction(cell);
            }
            _guaranteedCellsStack.Clear();
            _optionalCellsStack.Clear();
            _encountersQuestCellsStack.Clear();
            _encountersRequiredEquipmentCellsStack.Clear();
            _encountersBossCellsStack.Clear();
        }
    }
}
