// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CellRemoveInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CellRemoveInventoryStackReward : Reward
    {
        private readonly string _inventory;
        private readonly IAmount _amount;
        private readonly string _stackId;
        private readonly int _partId;
        private readonly int _cell;

        // PORTED_RVA: 0x46d85b8
        public CellRemoveInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _amount = BuildTypedDescription<IAmount>(descrNode.GetNode("amount"));
            _stackId = descrNode.GetString("stack_id", "");
            _partId = descrNode.GetInt("part_id");
            _cell = descrNode.GetInt("cell");
        }

        // PORTED_RVA: 0x46d8760
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            int amount = (int)_amount.Generate(entity, arguments);
            IInventoryCell cell = inventories.InventoryParts[_partId].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack.GetDescription().Id == _stackId)
            {
                if (amount < cell.Stack.GetAmount())
                {
                    cell.Stack.ChangeAmount(-amount);
                }
                else
                {
                    cell.Clear();
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d8d18
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<CharacterModel>("character").Get<IInventories>(_inventory);
        }
    }
}
