// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseSequenceItemDescription
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseSequenceItemDescription : Description.Description
    {
        // PORTED_RVA: 0x4699b14
        public ILabel Phrase { get; }

        // PORTED_RVA: 0x4699b1c
        public NotifyHudType OverrideHud { get; }

        // PORTED_RVA: 0x4699b24
        public float OverrideDuration { get; }

        // PORTED_RVA: 0x4699b2c
        public float OverrideDelay { get; }

        // PORTED_RVA: 0x4699b34
        public PhraseSequenceItemDescription(PhraseSequenceTreeNodeDescription parentDescription, IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Phrase = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("phrase") });
            OverrideHud = (NotifyHudType)descrNode.GetInt("override_hud", (int)parentDescription.DefaultPhraseHud);
            OverrideDuration = descrNode.GetFloat("override_duration", parentDescription.DefaultPhraseDuration);
            OverrideDelay = descrNode.GetFloat("override_delay", parentDescription.DefaultPhraseDelay);
        }
    }
}
