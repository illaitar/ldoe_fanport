// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.InboxStackTakeReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class InboxStackTakeReward : Reward
    {
        // PORTED_RVA: 0x46f7800
        public InboxStackTakeReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f7804
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = entity.Get<CharacterModel>("character");
            IInventories inventories = character.Inventories;
            string stackId = arguments.GetString("stack", string.Empty);
            InventoryStackDescription stackDescription = entity.Context.References.InventoryStacks[stackId];
            IInventoryStack template = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackId, stackDescription, EmptyRaw.Default);
            template.ChangeAmount(template.DefaultMaxAmount());
            template.SetAdditionalData(AdditionalData);
            int amount = (int)arguments.GetLong("amount", 0);
            int defaultMax = template.DefaultMaxAmount();
            int fullStacks = defaultMax != 0 ? amount / defaultMax : 0;
            for (int i = 0; i < fullStacks; i++)
            {
                inventories.Add(template.Clone());
            }
            int remainder = amount - fullStacks * defaultMax;
            if (remainder > 0)
            {
                IInventoryStack remainderStack = template.Clone();
                remainderStack.ChangeAmount(remainder - remainderStack.GetAmount());
                inventories.Add(remainderStack);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
