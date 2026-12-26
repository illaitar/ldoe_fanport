// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AttackRangeChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AttackRangeChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x604e5ac
        public AttackRangeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x604e5b4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            float attackRange = GetAttackRange(context, (CharacterModel)owner);
            Vector3 diff = ownerPos - targetPos;
            float sqrMagnitude = diff.sqrMagnitude;
            if (sqrMagnitude < attackRange * attackRange)
            {
                return true;
            }
            float magnitude = Mathf.Sqrt(sqrMagnitude);
            Vector3 point = targetPos + diff * ((magnitude - attackRange) / magnitude);
            return target.GetProperty<ActualProperty<Bounds>>("bounds").Value.Contains(point);
        }

        // PORTED_RVA: 0x604e9fc
        public virtual float GetAttackRange(BattleContext context, CharacterModel character)
        {
            return context.References.WeaponStatAmounts["attack_range"].Generate(context.Player, character.Weapon, character.WeaponStack);
        }
    }
}
