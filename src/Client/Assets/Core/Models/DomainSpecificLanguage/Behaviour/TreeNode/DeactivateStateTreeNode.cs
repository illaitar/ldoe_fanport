// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DeactivateStateTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DeactivateStateTreeNode : BehaviourTreeNode<DeactivateStateTreeNodeDescription>
    {
        // PORTED_RVA: 0x4683dc4
        public DeactivateStateTreeNode()
        {
        }

        // PORTED_RVA: 0x4683b34
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_description.States == null || _description.States.Count < 1)
            {
                behaviourOwner.States.Deactivate(_description.State);
            }
            else
            {
                foreach (string state in _description.States)
                {
                    behaviourOwner.States.Deactivate(state);
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
