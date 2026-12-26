// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetInWeaponRangeBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetInWeaponRangeBehaviourNodeCondition : BehaviourNodeCondition<LocationObjectTargetInWeaponRangeBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c396c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            LocationObjectModel target = GetTarget(behaviourOwner);
            if (target == null)
            {
                return false;
            }

            Vector3 ownerPos = behaviourOwner.Position;
            float attackRange = GetWeaponRange(behaviourOwner, player.Context.References.WeaponStatAmounts["attack_range"]);
            if (target.TryGetProperty<IPrimitiveProperty<Collider[]>>("collider", out IPrimitiveProperty<Collider[]> colliderProperty) && colliderProperty.Value != null)
            {
                float sqrRange = attackRange * attackRange;
                Vector3 ownerFlat = new Vector3(ownerPos.x, 0f, ownerPos.z);
                foreach (Collider collider in colliderProperty.Value)
                {
                    if (collider != null)
                    {
                        Vector3 closest = collider.ClosestPoint(ownerFlat);
                        float dx = ownerPos.x - closest.x;
                        float dz = ownerPos.z - closest.z;
                        if (dx * dx + dz * dz <= sqrRange)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }

            Vector3 targetPos = target.Position;
            float deltaX = ownerPos.x - targetPos.x;
            float deltaZ = ownerPos.z - targetPos.z;
            float sqrDist = deltaX * deltaX + deltaZ * deltaZ;
            if (sqrDist <= attackRange * attackRange)
            {
                return true;
            }

            BoundsProperty boundsProperty = target.GetProperty<BoundsProperty>("bounds");
            float dist = Mathf.Sqrt(sqrDist);
            float t = (dist - attackRange) / dist;
            Vector3 checkPoint = new Vector3(targetPos.x + deltaX * t, 0f, targetPos.z + deltaZ * t);
            return boundsProperty.Value.Contains(checkPoint);
        }

        // PORTED_RVA: 0x46c3d2c
        private static LocationObjectModel GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner.UseTarget.Item as LocationObjectModel;
        }

        // PORTED_RVA: 0x46c3dc4
        private static float GetWeaponRange(CharacterModel behaviourOwner, IAmount weaponRangeAmount)
        {
            return weaponRangeAmount.Generate(behaviourOwner.Context.Player, behaviourOwner.Weapon, behaviourOwner.WeaponStack);
        }

        // PORTED_RVA: 0x46c3eb4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c3eb8
        public LocationObjectTargetInWeaponRangeBehaviourNodeCondition()
        {
        }
    }
}
