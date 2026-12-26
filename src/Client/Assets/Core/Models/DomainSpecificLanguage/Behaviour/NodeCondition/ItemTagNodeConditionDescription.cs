// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ItemTagNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ItemTagNodeConditionDescription : BehaviourNodeConditionDescription<ItemTagNodeCondition>
    {
        // PORTED_RVA: 0x46c2c94
        public HashSet<string> Tag { get; }

        // PORTED_RVA: 0x46c2c9c
        public ItemTagNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Tag = descrNode.GetHashSetString("tag");
        }
    }
}
