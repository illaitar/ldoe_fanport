// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DriveTransportRewardTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DriveTransportRewardTreeNode : BehaviourTreeNode<DriveTransportRewardTreeNodeDescription>
    {
        // PORTED_RVA: 0x4688240
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.Transport == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", player);
            args.AddEntity("location", location);
            args.AddEntity("character", behaviourOwner);
            args.AddEntity("transport", behaviourOwner.Transport);
            _description.Reward.Award(player, args);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4688400
        public DriveTransportRewardTreeNode()
        {
        }
    }
}
