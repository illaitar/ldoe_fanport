// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FollowTargetPathChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class FollowTargetPathChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x60598a0
        public FollowTargetPathChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60598a4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            if (owner.GetProperty<IStates>("states")["busy"].Activated)
            {
                return false;
            }
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 targetPos = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            float attackRange = GetAttackRange(context, (CharacterModel)owner);
            Vector3 diff = ownerPos - targetPos;
            float sqrMagnitude = diff.sqrMagnitude;
            if (sqrMagnitude > attackRange * attackRange)
            {
                float magnitude = Mathf.Sqrt(sqrMagnitude);
                Vector3 point = targetPos + diff * ((magnitude - attackRange) / magnitude);
                return !target.GetProperty<ActualProperty<Bounds>>("bounds").Value.Contains(point);
            }
            return false;
        }

        // PORTED_RVA: 0x6059e90
        public float GetAttackRange(BattleContext context, CharacterModel character)
        {
            return context.References.WeaponStatAmounts["attack_range"].Generate(context.Player, character.Weapon, character.WeaponStack);
        }
    }
}
