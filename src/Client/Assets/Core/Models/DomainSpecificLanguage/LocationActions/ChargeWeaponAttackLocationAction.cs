// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ChargeWeaponAttackLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ChargeWeaponAttackLocationAction : AttackInMovementLocationActionBase<AttackInMovementLocationActionDescription>
    {
        // PORTED_RVA: 0x453d698
        public ChargeWeaponAttackLocationAction(
            AttackInMovementLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x453d710
        protected override bool CheckEnemyTargetToAttack(CharacterModel targetCharacter)
        {
            if (!Description.Avatars.Contains(targetCharacter.AvatarDescription.Id))
            {
                return false;
            }

            if (_damagedCharacters.Contains(targetCharacter))
            {
                return false;
            }

            if (!CheckEnemy(targetCharacter))
            {
                return false;
            }

            if (!CheckTargetAhead(targetCharacter.Position, Character.Position))
            {
                return false;
            }

            return CheckIntersection(targetCharacter, Character.Position);
        }

        // PORTED_RVA: 0x453d894
        private bool CheckTargetAhead(Vector3 targetPosition, Vector3 sourcePosition)
        {
            return Vector3.Angle((targetPosition - sourcePosition).normalized, _direction) <= 90f;
        }

        // PORTED_RVA: 0x453da84
        private bool CheckIntersection(CharacterModel target, Vector3 sourcePosition)
        {
            Bounds bounds = target.Bounds;
            float sizeX = bounds.extents.x * 2f;
            float sizeZ = bounds.extents.z * 2f;
            float radius = Mathf.Min(sizeX, sizeZ) * 0.5f;
            Vector3 start = new Vector3(bounds.center.x - sizeX * 0.5f + radius, 0f, bounds.center.z - sizeZ * 0.5f + radius);
            if (CheckCirclesIntersection(start, radius, sourcePosition))
            {
                return true;
            }

            Vector3 end = new Vector3(bounds.center.x + sizeX * 0.5f - radius, 0f, bounds.center.z + sizeZ * 0.5f - radius);
            if (start != end && CheckCirclesIntersection(end, radius, sourcePosition))
            {
                return true;
            }

            int steps = (int)((Mathf.Max(sizeX, sizeZ) - radius) / radius);
            for (int i = 2; i <= steps; i++)
            {
                if (CheckCirclesIntersection(start + Vector3.right * radius * (i - 1), radius, sourcePosition))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x453dce4
        private bool CheckCirclesIntersection(Vector3 targetPosition, float targetRadius, Vector3 sourcePosition)
        {
            float radius = Description.Radius;
            if ((targetPosition - sourcePosition).sqrMagnitude > (radius + targetRadius) * (radius + targetRadius))
            {
                return false;
            }

            float radius2 = radius + radius;
            Vector3 backPos = sourcePosition + _direction * radius2 * -0.75f;
            return (targetPosition - backPos).sqrMagnitude <= (radius2 + targetRadius) * (radius2 + targetRadius);
        }
    }
}
