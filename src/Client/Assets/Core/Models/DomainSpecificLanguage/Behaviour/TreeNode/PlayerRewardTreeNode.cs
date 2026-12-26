// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PlayerRewardTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PlayerRewardTreeNode : BehaviourTreeNode<RewardTreeNodeDescription>
    {
        // PORTED_RVA: 0x469ae10
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("location", location);
            args.AddEntity("character", behaviourOwner);
            _description.Reward.Award(player, args);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469af64
        public PlayerRewardTreeNode()
        {
        }
    }
}
