// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddStatTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddStatTreeNode : BehaviourTreeNode<AddStatTreeNodeDescription>
    {
        // PORTED_RVA: 0x467ee94
        public AddStatTreeNode()
        {
        }

        // PORTED_RVA: 0x467ecbc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.Stats.TryGetValue(_description.Stat, out IResource stat))
            {
                stat.SetAmount(stat.GetAmount() + _description.Amount);
            }
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
