// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.InventoriesItemTagNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class InventoriesItemTagNodeConditionDescription : BehaviourNodeConditionDescription<InventoriesItemTagNodeCondition>
    {
        // PORTED_RVA: 0x46c1964
        public HashSet<string> Tag { get; }

        // PORTED_RVA: 0x46c196c
        public string Inventories { get; }

        // PORTED_RVA: 0x46c1974
        public InventoriesItemTagNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Tag = descrNode.GetHashSetString("tag");
            Inventories = descrNode.GetString("inventories", string.Empty);
        }
    }
}
