// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetLocationTriggerTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetLocationTriggerTreeNode : BehaviourTreeNode<SetLocationTriggerTreeNodeDescription>
    {
        // PORTED_RVA: 0x469e794
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            location.SetTrigger(_description.Trigger, _description.Value, _description.IsTemp);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469e7d0
        public SetLocationTriggerTreeNode()
        {
        }
    }
}
