// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddToPartyTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddToPartyTreeNode : BehaviourTreeNode<AddToPartyTreeNodeDescription>
    {
        // PORTED_RVA: 0x467ef68
        public AddToPartyTreeNode()
        {
        }

        // PORTED_RVA: 0x467ef34
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            location.AddToParty(_description.Party, behaviourOwner);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
