// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseAboutBattleTagTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseAboutBattleTagTreeNodeDescription : BehaviourTreeNodeDescription<PhraseAboutBattleTagTreeNode>
    {
        // PORTED_RVA: 0x46999ec
        public string Phrase { get; }

        // PORTED_RVA: 0x46999f4
        public NotifyHudType Hud { get; }

        // PORTED_RVA: 0x46999fc
        public float Duration { get; }

        // PORTED_RVA: 0x4699a04
        public PhraseAboutBattleTagTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Phrase = descrNode.GetString("phrase", string.Empty);
            Hud = (NotifyHudType)descrNode.GetInt("hud", 0);
            Duration = descrNode.GetFloat("duration", 2f);
        }
    }
}
