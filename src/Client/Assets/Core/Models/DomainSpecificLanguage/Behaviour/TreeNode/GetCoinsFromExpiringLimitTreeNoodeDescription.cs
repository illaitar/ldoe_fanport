// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GetCoinsFromExpiringLimitTreeNoodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GetCoinsFromExpiringLimitTreeNoodeDescription : BehaviourTreeNodeDescription<GetCoinsFromExpiringLimitTreeNode>
    {
        // PORTED_RVA: 0x468c354
        public string ServerResourcePair { get; }

        // PORTED_RVA: 0x468c35c
        public string ActionStatusVar { get; }

        // PORTED_RVA: 0x468c364
        public string ActionId { get; }

        // PORTED_RVA: 0x468c36c
        public int Amount { get; }

        // PORTED_RVA: 0x468c374
        public GetCoinsFromExpiringLimitTreeNoodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ServerResourcePair = descrNode.GetString("server_resource_pair", string.Empty);
            ActionStatusVar = descrNode.GetString("action_status_var", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
            Amount = descrNode.GetInt("amount", 0);
        }
    }
}
