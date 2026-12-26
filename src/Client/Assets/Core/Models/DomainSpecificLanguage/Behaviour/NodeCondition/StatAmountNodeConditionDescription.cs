// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatAmountNodeConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatAmountNodeConditionDescription : BehaviourNodeConditionDescription<StatAmountNodeCondition>
    {
        // PORTED_RVA: 0x46c8618
        // PORTED_RVA: 0x46c8620
        public string Stat { get; private set; }

        // PORTED_RVA: 0x46c8628
        // PORTED_RVA: 0x46c8630
        public IAmount Amount { get; private set; }

        // PORTED_RVA: 0x46c8638
        public StatAmountNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stat = descrNode.GetString("stat", string.Empty);
            Amount = BuildTypedDescription<IAmount>(descrNode.GetNode("amount"));
        }
    }
}
