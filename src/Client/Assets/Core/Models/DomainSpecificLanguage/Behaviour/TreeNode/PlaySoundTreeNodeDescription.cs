// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PlaySoundTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PlaySoundTreeNodeDescription : BehaviourTreeNodeDescription<PlaySoundTreeNode>
    {
        // PORTED_RVA: 0x469aa38
        public string Sound { get; }

        // PORTED_RVA: 0x469aa40
        public double Delay { get; }

        // PORTED_RVA: 0x469aa48
        public PlaySoundTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
            Delay = descrNode.GetDouble("delay", 0.0);
        }
    }
}
