// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AttackTargetBehaviourTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AttackTargetBehaviourTreeNode : BehaviourTreeNode<AttackTargetBehaviourTreeNodeDescription>
    {
        private bool _started;
        private bool _skip;

        // PORTED_RVA: 0x467fe14
        public AttackTargetBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x467f8e4
        protected override void OnInit()
        {
            _started = false;
            _skip = false;
        }

        // PORTED_RVA: 0x467f8ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_skip)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!_started)
            {
                if (!behaviourOwner.States["default"].Activated)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                CharacterModel target = GetTarget(player, location, behaviourOwner);
                if (target == null)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                LocationActionDescriptionBase descr = player.References.LocationActions[behaviourOwner.Weapon.AttackAction];
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, behaviourOwner, target);
                location.Actions.AddAction(action);
                _started = true;
                return EBehaviourTreeNodeResult.RUNNING;
            }

            return behaviourOwner.States["default"].Activated
                ? EBehaviourTreeNodeResult.SUCCESS
                : EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x467fe00
        public override void Skip()
        {
            _skip = true;
        }

        // PORTED_RVA: 0x467fe0c
        public override void UnSkip()
        {
            _skip = false;
        }

        // PORTED_RVA: 0x467fd54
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
    }
}
