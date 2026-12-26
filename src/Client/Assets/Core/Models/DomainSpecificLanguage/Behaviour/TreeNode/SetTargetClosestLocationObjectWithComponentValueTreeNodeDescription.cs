// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetClosestLocationObjectWithComponentValueTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetClosestLocationObjectWithComponentValueTreeNodeDescription : BehaviourTreeNodeDescription<SetTargetClosestLocationObjectWithComponentValueTreeNode>
    {
        // PORTED_RVA: 0x469f244
        public string LocationObjectType { get; }

        // PORTED_RVA: 0x469f24c
        public string ComponentId { get; }

        // PORTED_RVA: 0x469f254
        public int ComponentValue { get; }

        // PORTED_RVA: 0x469f25c
        public SetTargetClosestLocationObjectWithComponentValueTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationObjectType = descrNode.GetString("location_object_type", string.Empty);
            ComponentId = descrNode.GetString("component_id", string.Empty);
            ComponentValue = descrNode.GetInt("component_value", 0);
        }
    }
}
