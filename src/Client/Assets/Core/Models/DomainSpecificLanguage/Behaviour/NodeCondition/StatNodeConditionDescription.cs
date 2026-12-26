// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatNodeConditionDescription : BehaviourNodeConditionDescription<StatNodeCondition>
    {
        // PORTED_RVA: 0x46c8b14
        public string Stat { get; }

        // PORTED_RVA: 0x46c8b1c
        public float Amount { get; }

        // PORTED_RVA: 0x46c8b24
        public StatNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stat = descrNode.GetString("stat", string.Empty);
            Amount = descrNode.GetFloat("amount", 0f);
        }
    }
}
