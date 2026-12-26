// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseTreeNodeDescription : BehaviourTreeNodeDescription<PhraseTreeNode>
    {
        // PORTED_RVA: 0x469a5f4
        public ILabel Phrase { get; }

        // PORTED_RVA: 0x469a5fc
        public NotifyHudType Hud { get; }

        // PORTED_RVA: 0x469a604
        public float Duration { get; }

        // PORTED_RVA: 0x469a60c
        public PhraseTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Phrase = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("phrase") });
            Hud = (NotifyHudType)descrNode.GetInt("hud", 0);
            Duration = descrNode.GetFloat("duration", 2f);
        }
    }
}
