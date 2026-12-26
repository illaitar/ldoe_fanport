// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatMaxNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatMaxNodeConditionDescription : BehaviourNodeConditionDescription<StatMaxNodeCondition>
    {
        // PORTED_RVA: 0x46c88a0
        public string Stat { get; }

        // PORTED_RVA: 0x46c88a8
        public StatMaxNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stat = descrNode.GetString("stat", string.Empty);
        }
    }
}
