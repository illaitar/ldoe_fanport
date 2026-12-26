// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.EmptyAttackObjectLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class EmptyAttackObjectLocationAction : ObjectLocationActionBase
    {
        private readonly CharacterModel _characterOwner;

        // PORTED_RVA: 0x4556ae8
        public EmptyAttackObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _characterOwner = (CharacterModel)_owner;
        }

        // PORTED_RVA: 0x4556ba0
        protected override bool Interact()
        {
            if (_characterOwner.EnemyTarget.Item == null && IsTimeToAttack())
            {
                CreateAttackAction(_context, _owner, null);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x4556cdc
        private void CreateAttackAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(_characterOwner.Weapon.AttackAction);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4556c1c
        private bool IsTimeToAttack()
        {
            return _context.TsNow.Now >= _characterOwner.NextAttackTs;
        }

        // PORTED_RVA: 0x4556ef4
        protected override string GetActionStateId()
        {
            return "attacking";
        }

        // PORTED_RVA: 0x4556f34
        protected override string GetPressedStateId()
        {
            return "attack_pressed";
        }

        // PORTED_RVA: 0x4556f74
        protected override bool CheckNeedToMove()
        {
            return false;
        }
    }
}
