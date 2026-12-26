// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier.AddAmountToStacksModifier
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier
{
    public class AddAmountToStacksModifier : TypedDescription, IStacksModifier, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x473f7ec
        public AddAmountToStacksModifier(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _amount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("amount", 0) });
        }

        // PORTED_RVA: 0x473f928
        public void Modify(IEntity entity, ref InventoryStackContext stackContext)
        {
            if (stackContext.Stack is LimitedInventoryStack stack)
            {
                double amount = _amount.Generate(entity);
                int maxAmount = stack.GetMaxAmount();
                stack.SetAmount((int)Math.Max(Math.Min(amount + stack.GetAmount(), maxAmount), 0.0));
            }
        }
    }
}
