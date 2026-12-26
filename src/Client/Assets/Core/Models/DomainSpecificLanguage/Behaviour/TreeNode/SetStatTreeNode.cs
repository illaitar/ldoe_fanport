// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetStatTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetStatTreeNode : BehaviourTreeNode<SetStatTreeNodeDescription>
    {
        // PORTED_RVA: 0x469ea7c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.Stats.TryGetValue(_description.Stat, out IResource resource))
            {
                resource.SetAmount(_description.Amount);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469ebf4
        public SetStatTreeNode()
        {
        }
    }
}
