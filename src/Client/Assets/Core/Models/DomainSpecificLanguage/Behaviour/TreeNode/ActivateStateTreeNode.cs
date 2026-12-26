// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ActivateStateTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ActivateStateTreeNode : BehaviourTreeNode<ActivateStateTreeNodeDescription>
    {
        // PORTED_RVA: 0x467e78c
        public ActivateStateTreeNode()
        {
        }

        // PORTED_RVA: 0x467e4fc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_description.States == null || _description.States.Count < 1)
            {
                behaviourOwner.States.Activate(_description.State);
            }
            else
            {
                foreach (string state in _description.States)
                {
                    behaviourOwner.States.Activate(state);
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
