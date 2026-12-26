// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AttackObjectTargetBehaviourTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AttackObjectTargetBehaviourTreeNode : BehaviourTreeNode<AttackObjectTargetBehaviourTreeNodeDescription>
    {
        private bool _started;
        private bool _skip;

        // PORTED_RVA: 0x467f844
        public AttackObjectTargetBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x467f380
        protected override void OnInit()
        {
            _started = false;
            _skip = false;
        }

        // PORTED_RVA: 0x467f388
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

                LocationObjectModel target = GetTarget(behaviourOwner);
                if (target == null || target.IsDead)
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

        // PORTED_RVA: 0x467f830
        public override void Skip()
        {
            _skip = true;
        }

        // PORTED_RVA: 0x467f83c
        public override void UnSkip()
        {
            _skip = false;
        }

        // PORTED_RVA: 0x467f798
        private LocationObjectModel GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner.UseTarget.Item as LocationObjectModel;
        }
    }
}
