// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddStackAmountReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddStackAmountReward : Reward, IStackReward, IReward, ITyped
    {
        // PORTED_RVA: 0x46d36cc
        public string Stack { get; }

        // PORTED_RVA: 0x46d36d4
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46d36dc
        public AddStackAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Stack = descrNode.GetString("stack", "");
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount"));
        }

        // PORTED_RVA: 0x46d3858
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string inventoryId = arguments.GetString("inventory_id", "");
            IInventories inventories = GetInventories(entity, inventoryId);
            int amount = (int)Amount.Generate(entity, arguments);
            int partId = (int)arguments.GetLong("part_id");
            int cellId = (int)arguments.GetLong("cell_id");
            inventories.AddStackAmount(Stack, amount, partId, cellId);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d3bc8
        private IInventories GetInventories(IEntity entity, string id)
        {
            return entity.Get<IInventories>(id);
        }
    }
}
