// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StraightFollowTargetBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StraightFollowTargetBehaviourTreeNode : BehaviourTreeNode<StraightFollowTargetBehaviourTreeNodeDescription>
    {
        private ILocationAction _action;

        // PORTED_RVA: 0x46a3590
        protected override void OnInit()
        {
            _action = null;
        }

        // PORTED_RVA: 0x46a359c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (!behaviourOwner.States["default"].Activated && _action == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if ((behaviourOwner.Position - target.Position).sqrMagnitude <= 0f)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (_action != null)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            FollowLocationActionDescription descr = player.References.LocationActions.Get<FollowLocationActionDescription>("follow_bounced_target");
            _action = new StraightFollowLocationAction(descr, context, behaviourOwner, target, _description.IgnoreNavMesh);
            location.Actions.AddAction(_action);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x46a3870
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x46a391c
        public StraightFollowTargetBehaviourTreeNode()
        {
        }
    }
}
