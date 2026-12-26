// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HarpoonAttackLocationAction
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class HarpoonAttackLocationAction : WeaponAttackLocationAction<HarpoonWeaponAttackLocationActionDescription>
    {
        // PORTED_RVA: 0x4565e58
        public HarpoonAttackLocationAction(HarpoonWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4565ed0
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            int damage = (int)Math.Round((double)CalculateDamage(Weapon, Target, critical));
            ArrowLocationActionDescription arrowDesc = _player.Context.References.LocationActions.Get<ArrowLocationActionDescription>(Description.HitAction);
            HitArrowLocationAction hitArrowAction = new HitArrowLocationAction(
                arrowDesc,
                _player,
                _location,
                Character,
                Target,
                Description.ArrowSpeed,
                damage,
                hitState,
                _isPlayer,
                Weapon,
                _weaponStack,
                _context.AnalyticsManager);
            _location.Actions.AddAction(hitArrowAction);
            if (_weaponStack != null)
            {
                DecreaseDurability();
            }
        }

        // PORTED_RVA: 0x4566540
        protected override void MissShot()
        {
            ArrowLocationActionDescription arrowDesc = _player.Context.References.LocationActions.Get<ArrowLocationActionDescription>(Description.MissAction);
            MissArrowLocationAction missArrowAction = new MissArrowLocationAction(
                arrowDesc,
                _player,
                _location,
                Character,
                Description.ArrowSpeed);
            _location.Actions.AddAction(missArrowAction);
        }
    }
}
