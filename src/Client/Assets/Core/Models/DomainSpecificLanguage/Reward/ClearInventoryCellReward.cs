// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearInventoryCellReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearInventoryCellReward : Reward
    {
        private readonly string _inventory;
        private readonly int _partId;
        private readonly int _cell;

        // PORTED_RVA: 0x46d9f9c
        public ClearInventoryCellReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "equip");
            _partId = descrNode.GetInt("part_id");
            _cell = descrNode.GetInt("cell");
        }

        // PORTED_RVA: 0x46da090
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            IInventoryCell cell = inventories.InventoryParts[_partId].Cells[_cell];
            if (!cell.IsEmpty())
            {
                cell.Clear();
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46da334
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
