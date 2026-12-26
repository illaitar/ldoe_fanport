// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier.AddDurabilityToStacksModifier
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier
{
    public class AddDurabilityToStacksModifier : TypedDescription, IStacksModifier, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IAmount _durability;

        // PORTED_RVA: 0x473fae4
        public AddDurabilityToStacksModifier(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _durability = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("durability", 0) });
        }

        // PORTED_RVA: 0x473fc20
        public void Modify(IEntity entity, ref InventoryStackContext stackContext)
        {
            if (stackContext.Stack is IDurabilityInventoryStack stack)
            {
                double durability = _durability.Generate(entity);
                int maxDurability = stack.GetDecreasedMaximumDurability();
                stack.SetDurability((int)Math.Max(Math.Min(durability + stack.Durability, maxDurability), 0.0));
            }
        }
    }
}
