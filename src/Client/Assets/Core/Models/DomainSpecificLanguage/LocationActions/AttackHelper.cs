// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackHelper
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public static class AttackHelper
    {
        public const float MinThrowFlightTime = 0.05f;

        // PORTED_RVA: 0x451e144
        public static Vector3 GetCharacterPositionWithoutY(CharacterModel character)
        {
            return new Vector3(character.Position.x, 0f, character.Position.z);
        }

        // PORTED_RVA: 0x451e194
        public static ValueTuple<Vector3, bool> CalcFinishPosition(LocationModel location, CharacterModel owner, float maxDistance)
        {
            Vector3 forward = Quaternion.Euler(0f, owner.Rotation.y, 0f) * Vector3.forward;
            Vector3 startPosition = GetCharacterPositionWithoutY(owner);
            Vector3 targetPosition = startPosition + forward * maxDistance;
            Vector3[] path = location.FindPathToNearestObstacle(startPosition, targetPosition);
            if (path != null && path.Length > 0)
            {
                return new ValueTuple<Vector3, bool>(path[path.Length - 1], true);
            }

            return new ValueTuple<Vector3, bool>(targetPosition, false);
        }

        // PORTED_RVA: 0x451e374
        public static ValueTuple<Vector3, bool> CalcFinishPositionWithBounds(LocationModel location, CharacterModel owner, float maxDistance, Bounds bounds)
        {
            (Vector3 finishPosition, bool interrupted) = CalcFinishPosition(location, owner, maxDistance);
            return new ValueTuple<Vector3, bool>(finishPosition, interrupted || !bounds.Contains(finishPosition));
        }

        // PORTED_RVA: 0x451e444
        public static double CalcMovementTime(double acceleration, double maxSpeed, double distance)
        {
            double timeToMax = maxSpeed / acceleration;
            double accelDist = timeToMax * acceleration * 0.5 * timeToMax;
            if (distance <= accelDist)
            {
                return Math.Sqrt((distance + distance) / acceleration);
            }

            return timeToMax + (distance - accelDist) / maxSpeed;
        }

        // PORTED_RVA: 0x451e4dc
        public static void LookAtTarget(CharacterModel owner, LocationModel location, IPointOfInterest targetPoint)
        {
            Vector3 targetPosition = targetPoint.Generate(location.Context.Player, location, owner, location.Context.Arguments);
            LookAtTarget(owner, targetPosition);
        }

        // PORTED_RVA: 0x451e5d0
        public static void LookAtTarget(CharacterModel owner, Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - owner.Position).normalized;
            if (direction == Vector3.zero)
            {
                return;
            }

            owner.SetLookAngle(direction.RotationVector());
        }

        // PORTED_RVA: 0x451e77c
        public static float CalculateFlightTime(Vector3 currentPosition, Vector3 targetPosition, float gravity = 9.81f)
        {
            float dy = Math.Abs(targetPosition.y - currentPosition.y);
            return Mathf.Sqrt((dy + dy) / Math.Abs(gravity));
        }

        // PORTED_RVA: 0x451e794
        public static Vector3 CalculateFlightPosition(Vector3 startPosition, Vector3 velocity, float time, float gravity = 9.81f)
        {
            return startPosition + velocity * time + gravity * 0.5f * time * time * Vector3.down;
        }

        // PORTED_RVA: 0x451e858
        public static Vector3 CalculateVelocity(Vector3 currentPosition, Vector3 targetPosition, float timeToReachTarget, float gravity = 9.81f)
        {
            if (timeToReachTarget > 0f)
            {
                float vx = (targetPosition.x - currentPosition.x) / timeToReachTarget;
                float vy = (targetPosition.y - currentPosition.y) / timeToReachTarget + 0.5f * gravity * timeToReachTarget;
                float vz = (targetPosition.z - currentPosition.z) / timeToReachTarget;
                return new Vector3(vx, vy, vz);
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x451c8e4
        public static IEnumerable<CharacterModel> GetAllCharacters(LocationModel location)
        {
            yield return location.Context.Player.Character;
            foreach (CharacterModel character in location.Characters)
            {
                yield return character;
            }
        }

        // PORTED_RVA: 0x451e904
        public static void SwitchCharacterBusyState(CharacterModel character, bool state)
        {
            if (state)
            {
                character.States.Deactivate("default");
                character.States.Activate("attacking");
            }
            else
            {
                character.States.Deactivate("attacking");
                character.States.Activate("default");
            }
        }

        // PORTED_RVA: 0x451eb20
        public static List<Collider> CollectNonTriggerColliders(ThrowableItemController controller)
        {
            Collider[] colliders = controller.GetComponentsInChildren<Collider>(true);
            List<Collider> result = new List<Collider>(colliders.Length);
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (collider != null && !collider.isTrigger)
                {
                    result.Add(collider);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x451ece0
        public static int ApplyArmorReduction(float damage, CharacterModel target, WeaponDescription weapon)
        {
            double penetration = weapon.ArmorPenetrationModifier.Generate(target);
            double armor = target.Stats["armor"].GetAmount();
            double effectiveArmor = (1.0 - penetration) * armor * 0.05999999865889549;
            float reducedDamage = (1f - (float)(effectiveArmor / (effectiveArmor + 1.0))) * damage;
            return (int)Math.Round(reducedDamage);
        }
    }
}
