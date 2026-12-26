// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LocationRewardTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LocationRewardTreeNode : BehaviourTreeNode<LocationRewardTreeNodeDescription>
    {
        // PORTED_RVA: 0x4695e30
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", player);
            _description.Reward.Award(location, args);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4695f50
        public LocationRewardTreeNode()
        {
        }
    }
}
