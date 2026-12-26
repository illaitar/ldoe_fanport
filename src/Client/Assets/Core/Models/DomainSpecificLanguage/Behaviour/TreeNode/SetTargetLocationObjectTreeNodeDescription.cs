// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetLocationObjectTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetLocationObjectTreeNodeDescription : BehaviourTreeNodeDescription<SetTargetLocationObjectTreeNode>
    {
        public ILabel LocationObjectId;
        public bool CheckHealthComponent;

        // PORTED_RVA: 0x469fd88
        public SetTargetLocationObjectTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationObjectId = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("location_object_id") });
            CheckHealthComponent = descrNode.GetBool("check_health_component", false);
        }
    }
}
