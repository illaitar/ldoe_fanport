// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ToolConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ToolConditionDescription : BehaviourNodeConditionDescription<ToolCondition>
    {
        // PORTED_RVA: 0x46cb6dc
        // PORTED_RVA: 0x46cb6e4
        public string Tool { get; private set; }

        // PORTED_RVA: 0x46cb6ec
        public ToolConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Tool = descrNode.GetString("tool", string.Empty);
        }
    }
}
