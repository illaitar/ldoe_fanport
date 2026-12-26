// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetLocationObjectTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetLocationObjectTreeNode : BehaviourTreeNode<SetTargetLocationObjectTreeNodeDescription>
    {
        // PORTED_RVA: 0x469f984
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (locationObject.Description.Id == _description.LocationObjectId.GetLabel(behaviourOwner) && (!_description.CheckHealthComponent || !locationObject.IsDead))
                {
                    behaviourOwner.UseTarget.Item = locationObject;
                    return EBehaviourTreeNodeResult.SUCCESS;
                }
            }

            return EBehaviourTreeNodeResult.FAIL;
        }

        // PORTED_RVA: 0x469fd40
        public SetTargetLocationObjectTreeNode()
        {
        }
    }
}
