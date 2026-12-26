// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomPhraseTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomPhraseTreeNodeDescription : BehaviourTreeNodeDescription<RandomPhraseTreeNode>
    {
        // PORTED_RVA: 0x469c790
        public List<string> Phrases { get; }

        // PORTED_RVA: 0x469c798
        public NotifyHudType Hud { get; }

        // PORTED_RVA: 0x469c7a0
        public float Duration { get; }

        // PORTED_RVA: 0x469c7a8
        public RandomPhraseTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Phrases = descrNode.GetStringList("phrases");
            Hud = (NotifyHudType)descrNode.GetInt("hud", 0);
            Duration = descrNode.GetFloat("duration", 2f);
        }
    }
}
