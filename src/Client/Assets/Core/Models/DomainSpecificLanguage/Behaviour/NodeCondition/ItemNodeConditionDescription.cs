// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ItemNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ItemNodeConditionDescription : BehaviourNodeConditionDescription<ItemNodeCondition>
    {
        // PORTED_RVA: 0x46c200c
        public string Item { get; }

        // PORTED_RVA: 0x46c2014
        public int Amount { get; }

        // PORTED_RVA: 0x46c201c
        public ItemNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Item = descrNode.GetString("item", string.Empty);
            Amount = descrNode.GetInt("amount", 0);
        }
    }
}
