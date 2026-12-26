// PORTED_CLASS: Assets.Core.Models.PlayerInventories.WeaponSetDurabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class WeaponSetDurabilityReward : Reward
    {
        private readonly string _inventory;
        private readonly int _partId;
        private readonly int _cell;
        private readonly string _stack;
        private readonly int _rechargeAmount;
        private readonly int _decreaseMaxDurability;

        // PORTED_RVA: 0x5ca33e0
        public WeaponSetDurabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _partId = descrNode.GetInt("part_id", 0);
            _cell = descrNode.GetInt("cell", 0);
            _stack = descrNode.GetString("stack", "");
            _rechargeAmount = descrNode.GetInt("recharge_amount", 0);
            _decreaseMaxDurability = descrNode.GetInt("decrease_max_durability", 0);
        }

        // PORTED_RVA: 0x5ca3588
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IDurabilityInventoryStack stack = GetStack(entity);
            if (stack != null)
            {
                stack.DurabilityStackDescription.Recharge(stack, _rechargeAmount, _decreaseMaxDurability);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x5ca3694
        private IDurabilityInventoryStack GetStack(IEntity entity)
        {
            IInventoryCell cell = entity.Get<IInventories>(_inventory).InventoryParts[_partId].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack.Id == _stack)
            {
                return cell.Stack as IDurabilityInventoryStack;
            }

            return null;
        }
    }
}
