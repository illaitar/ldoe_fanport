// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PhraseTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PhraseTreeNode : BehaviourTreeNode<PhraseTreeNodeDescription>
    {
        // PORTED_RVA: 0x469a458
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            string label = _description.Phrase.GetLabel(player, player.Context.Arguments);
            behaviourOwner.CallPhrase(label, _description.Hud, _description.Duration, !(_description.Phrase is FormatLabel));
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469a5ac
        public PhraseTreeNode()
        {
        }
    }
}
