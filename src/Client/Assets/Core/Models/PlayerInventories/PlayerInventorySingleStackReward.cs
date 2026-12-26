// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventorySingleStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventorySingleStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _inventory;
        private readonly string _stack;

        // PORTED_RVA: 0x5c9f0d4
        public string Stack => _stack;

        // PORTED_RVA: 0x5c9f0dc
        public PlayerInventorySingleStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _stack = descrNode.GetString("stack", "");
        }

        // PORTED_RVA: 0x5c9f1ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            InventoryStackDescription description = References.Instance.InventoryStacks[_stack];
            SingleInventoryStack stack = new SingleInventoryStack(_stack, description, EmptyRaw.Default);
            stack.SetAdditionalData(AdditionalData);
            inventories.Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
