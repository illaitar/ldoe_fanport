// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ShareRevengeInventoryReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ShareRevengeInventoryReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _inventoryId;
        private readonly HashSet<string> _buildingsId;

        // PORTED_RVA: 0x4728380
        public ShareRevengeInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoryId = descrNode.GetString("inventory_id", string.Empty);
            _buildingsId = descrNode.GetHashSetString("buildings_id");
        }

        // PORTED_RVA: 0x472844c
        protected override IRewardResult OnAward(IEntity player, IArguments arguments = null)
        {
            Random random = new Random();
            IInventories revengeInventory = player.Get<PlayerInventoriesModel>("player_inventories").Get(_inventoryId);
            List<IInventoryCell> sourceCells = new List<IInventoryCell>();
            foreach (IInventory part in revengeInventory.InventoryParts)
            {
                sourceCells.AddRange(part.Cells);
            }

            LocationModel location = (LocationModel)arguments.GetEntity("location");
            Dictionary<IInventoryCell, CustomTuple<IInventories, int>> targetCells = new Dictionary<IInventoryCell, CustomTuple<IInventories, int>>();
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures)
            {
                if (_buildingsId.Contains(((IBuilding)furniture).Description.Id))
                {
                    IInventories furnitureInventories = furniture.Get<IInventories>("inventories");
                    foreach (IInventory part in furnitureInventories.InventoryParts)
                    {
                        for (int i = 0; i < part.Cells.Count; i++)
                        {
                            targetCells[part.Cells[i]] = new CustomTuple<IInventories, int>(furnitureInventories, i);
                        }
                    }
                }
            }

            List<IInventoryCell> remainingTargets = new List<IInventoryCell>(targetCells.Keys);
            for (int i = 0; i < sourceCells.Count; i++)
            {
                if (remainingTargets.Count <= 0)
                {
                    break;
                }

                IInventoryCell sourceCell = sourceCells[i];
                int targetIdx = random.Next(0, remainingTargets.Count);
                IInventoryCell targetCell = remainingTargets[targetIdx];
                CustomTuple<IInventories, int> targetInfo = targetCells[targetCell];
                if (!sourceCell.IsEmpty())
                {
                    revengeInventory.DragItemTo(0, i, targetInfo.Item1, targetCell.InventoryIndex, targetInfo.Item2);
                }

                remainingTargets.RemoveAt(targetIdx);
            }

            revengeInventory.ClearCells();
            return new EmptyRewardResult(string.Empty);
        }
    }
}
