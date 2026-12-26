// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetSelfAsTargetTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetSelfAsTargetTreeNode : BehaviourTreeNode<SetSelfAsTargetTreeNodeDescription>
    {
        // PORTED_RVA: 0x469e948
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!location.Characters.TryGetIndex(behaviourOwner, out string index))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.SetTarget(index);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469e9dc
        public SetSelfAsTargetTreeNode()
        {
        }
    }
}
