// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LimitedInventoryStackRewardBase
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class LimitedInventoryStackRewardBase : Reward, IStackReward, IReward, ITyped
    {
        protected readonly string _stack;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x46fd5c4
        public string Stack => _stack;

        // PORTED_RVA: 0x46fd5cc
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x46fc9c4
        protected LimitedInventoryStackRewardBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", string.Empty);
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46fd0e0
        public IInventoryStack GetInventoryStack(IEntity entity, IArguments arguments = null)
        {
            InventoryStackDescription description = entity.Context.References.InventoryStacks[_stack];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
            stack.ChangeAmount((int)_amount.Generate(entity, arguments));
            stack.SetAdditionalData(AdditionalData);
            return stack;
        }
    }
}
