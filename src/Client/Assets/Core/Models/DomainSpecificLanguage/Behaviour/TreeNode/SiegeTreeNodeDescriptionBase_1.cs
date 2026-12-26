// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SiegeTreeNodeDescriptionBase`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SiegeTreeNodeDescriptionBase<T> : BehaviourTreeNodeDescription<T>, ISiegeTreeNodeDescriptionBase where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7a95b18
        public string ActionType { get; }

        // PORTED_RVA: 0x7a95b20
        public string AlarmVar { get; }

        // PORTED_RVA: 0x7a95b28
        public SiegeTreeNodeDescriptionBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ActionType = descrNode.GetString("action_type", string.Empty);
            AlarmVar = descrNode.GetString("alarm_var", string.Empty);
        }
    }
}
