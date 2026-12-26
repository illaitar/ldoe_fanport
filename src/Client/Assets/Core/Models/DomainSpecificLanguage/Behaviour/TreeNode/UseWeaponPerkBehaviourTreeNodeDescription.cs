// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseWeaponPerkBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseWeaponPerkBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<UseWeaponPerkBehaviourTreeNode>
    {
        // PORTED_RVA: 0x46a62f0
        public bool SendAnalytics { get; }

        // PORTED_RVA: 0x46a62f8
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x46a6300
        public UseWeaponPerkBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SendAnalytics = descrNode.GetBool("send_analytics", false);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
        }
    }
}
