// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DistanceDamageChangeLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DistanceDamageChangeLocationAction : WeaponPerkAttackLocationAction
    {
        private readonly DistanceDamageChangeLocationActionDescription _description;

        // PORTED_RVA: 0x454f374
        public DistanceDamageChangeLocationAction(DistanceDamageChangeLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
        }

        // PORTED_RVA: 0x454f3a4
        protected override int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            int damage = base.CalculateDamage(weapon, target, critical);
            float distance = Vector3.Distance(Character.Position, target.Position);
            float result = (float)(_description.Multiplier * damage + damage + _description.DistanceMultiplier * (distance * damage));
            return (int)Mathf.Max(0f, result);
        }
    }
}
