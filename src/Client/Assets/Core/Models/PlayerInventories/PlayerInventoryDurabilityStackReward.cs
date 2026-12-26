// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryDurabilityStackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryDurabilityStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly IAmount _durability;
        protected readonly string _inventory;

        // PORTED_RVA: 0x5c9d650
        public string Stack => _stack;

        // PORTED_RVA: 0x5c9d658
        public IAmount Durability => _durability;

        // PORTED_RVA: 0x5c9d660
        public string Inventory => _inventory;

        // PORTED_RVA: 0x5c9d668
        public PlayerInventoryDurabilityStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _durability = BuildTyped<IAmount>(descrNode.GetValue("durability", 0));
            _inventory = descrNode.GetString("inventory", "");
        }

        // PORTED_RVA: 0x5c9d828
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IDurabilityInventoryStack stack = CreateStack(entity, arguments);
            entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).Add(stack);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x5c9d9f8
        protected IDurabilityInventoryStack CreateStack(IEntity entity, IArguments arguments)
        {
            InventoryStackDescription description = entity.Context.References.InventoryStacks[_stack];
            IDurabilityInventoryStack stack = (IDurabilityInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
            double durability = _durability.Generate(entity, arguments);
            stack.ChangeDurability((int)durability - stack.Durability);
            stack.SetAdditionalData(AdditionalData);
            return stack;
        }
    }
}
