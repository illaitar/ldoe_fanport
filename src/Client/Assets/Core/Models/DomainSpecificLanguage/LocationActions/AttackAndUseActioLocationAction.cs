// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackAndUseActioLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AttackAndUseActioLocationAction : WeaponAttackLocationAction<AttackAndUseActioLocationActionDescription>
    {
        // PORTED_RVA: 0x451da20
        public AttackAndUseActioLocationAction(
            AttackAndUseActioLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x451da98
        protected override void HitBehaviour(
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            bool critical)
        {
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
            if (Target.States["stun"].Activated || Target.States["stun_resist"].Activated)
            {
                return;
            }

            LocationActionDescriptionBase description = _context.References.LocationActions[Description.ActionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, _context, Character, Target);
            _context.LocationModel.Actions.AddAction(action);
        }
    }
}
