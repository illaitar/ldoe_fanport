// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.ConditionEventPremiumSecondaryProfitDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class ConditionEventPremiumSecondaryProfitDescription : TypedDescription, IEventPremiumSecondaryProfitDescription, ITyped
    {
        public IRequirement Requirement { get; private set; }
        public IEventPremiumSecondaryProfitDescription TrueProfitDescription { get; private set; }
        public IEventPremiumSecondaryProfitDescription FalseProfitDescription { get; private set; }

        // PORTED_RVA: 0x4f91c2c
        public ConditionEventPremiumSecondaryProfitDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            TrueProfitDescription = BuildTypedDescription<IEventPremiumSecondaryProfitDescription>(descrNode.GetNode("true_profit_description"));
            FalseProfitDescription = BuildTypedDescription<IEventPremiumSecondaryProfitDescription>(descrNode.GetNode("false_profit_description"));
        }

        // PORTED_RVA: 0x4f91d70
        public ProfitLayoutState GetLayoutState(IEntity entity)
        {
            return Requirement.Check(entity, entity.Context.Arguments)
                ? TrueProfitDescription.GetLayoutState(entity)
                : FalseProfitDescription.GetLayoutState(entity);
        }
    }
}
