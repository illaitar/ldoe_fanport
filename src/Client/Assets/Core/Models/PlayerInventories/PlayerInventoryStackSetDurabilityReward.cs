// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryStackSetDurabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryStackSetDurabilityReward : Reward
    {
        private readonly IAmount _amount;
        private readonly string _inventory;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x5c9fb4c
        public PlayerInventoryStackSetDurabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _inventory = descrNode.GetString("inventory", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x5c9fd34
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IInventoryStack stack = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).InventoryParts[_part].Cells[_cell].Stack;
            int amount = (int)_amount.Generate(entity, arguments);
            ((DurabilityInventoryStack)stack).SetDurability(amount);
            return new EmptyRewardResult(Type);
        }
    }
}
