// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseSequenceTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseSequenceTreeNodeDescription : BehaviourTreeNodeDescription<PhraseSequenceTreeNode>
    {
        // PORTED_RVA: 0x469a238
        public NotifyHudType DefaultPhraseHud { get; }

        // PORTED_RVA: 0x469a240
        public float DefaultPhraseDuration { get; }

        // PORTED_RVA: 0x469a248
        public float DefaultPhraseDelay { get; }

        // PORTED_RVA: 0x469a250
        public IList<PhraseSequenceItemDescription> Phrases { get; }

        // PORTED_RVA: 0x469a258
        public PhraseSequenceTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            DefaultPhraseHud = (NotifyHudType)descrNode.GetInt("default_phrase_hud", 0);
            DefaultPhraseDuration = descrNode.GetFloat("default_phrase_duration", 2f);
            DefaultPhraseDelay = descrNode.GetFloat("default_phrase_delay", 1f);
            Phrases = CreateDescriptionList(descrNode.GetNodeList("phrases"), node => new PhraseSequenceItemDescription(this, node));
        }
    }
}
