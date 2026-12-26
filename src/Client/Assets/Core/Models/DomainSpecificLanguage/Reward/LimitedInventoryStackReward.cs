// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LimitedInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LimitedInventoryStackReward : LimitedInventoryStackRewardBase
    {
        // PORTED_RVA: 0x46fc9c0
        public LimitedInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46fcb48
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = GetInventories(entity);
            IInventoryStack inventoryStack = GetInventoryStack(entity, arguments);
            List<IInventoryStack> stacks = new List<IInventoryStack> { inventoryStack };
            (bool isOver, int excessive) = InventoriesHelper.IsOverMaxAmount(inventoryStack, (int)Amount.Generate(entity, arguments));
            if (isOver)
            {
                stacks.AddRange(InventoriesHelper.GetAdditionalStacksOverMaxAmount(inventoryStack, excessive));
                inventoryStack.SetAmount(inventoryStack.DefaultMaxAmount());
            }
            int addAmount = 0;
            int restAmount = 0;
            foreach (IInventoryStack stack in stacks)
            {
                addAmount += stack.GetAmount();
                InventoriesAddInfo addInfo = inventories.Add(stack);
                if (!addInfo.Result)
                {
                    restAmount += stack.GetAmount();
                }
            }
            return new LimitedInventoryStackRewardResult(Type, _stack, addAmount, restAmount);
        }

        // PORTED_RVA: 0x46fd4e8
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<CharacterModel>("character").Inventories;
        }
    }
}
