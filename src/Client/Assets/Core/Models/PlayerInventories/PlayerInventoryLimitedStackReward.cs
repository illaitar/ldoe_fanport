// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryLimitedStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryLimitedStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _stack;
        private readonly IAmount _amount;
        private readonly string _inventory;

        // PORTED_RVA: 0x5c9eb18
        public string Stack => _stack;

        // PORTED_RVA: 0x5c9eb20
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x5c9eb28
        public string Inventory => _inventory;

        // PORTED_RVA: 0x5c9eb30
        public PlayerInventoryLimitedStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", "");
            _amount = BuildDescription<IAmount>(descrNode.GetValue("amount", 0));
            _inventory = descrNode.GetString("inventory", "");
        }

        // PORTED_RVA: 0x5c9ecf0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            LimitedInventoryStackDescription description = (LimitedInventoryStackDescription)References.Instance.InventoryStacks[_stack];
            LimitedInventoryStack stack = new LimitedInventoryStack(_stack, description, EmptyRaw.Default);
            stack.ChangeAmount((int)_amount.Generate(entity, arguments));
            stack.SetAdditionalData(AdditionalData);
            entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory).Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
