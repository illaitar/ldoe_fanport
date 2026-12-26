// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetInWeaponRangeBehaviourNodeCondition
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.WeaponStatAmount;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetInWeaponRangeBehaviourNodeCondition : BehaviourNodeCondition<TargetInWeaponRangeBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ca110
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }

            Vector3 ownerPos = behaviourOwner.Position;
            Vector3 followPoint = target.GetPointToFollow(new Vector3(ownerPos.x, 0f, ownerPos.z));
            float weaponRange = GetWeaponRange(behaviourOwner, player.Context.References.WeaponStatAmounts["attack_range"], target);
            Bounds bounds = target.GetProperty<ActualProperty<Bounds>>("bounds").Value;

            float dx = ownerPos.x - followPoint.x;
            float dz = ownerPos.z - followPoint.z;
            float distance = (float)Math.Sqrt(dx * dx + dz * dz);
            float t = (distance - weaponRange) / distance;
            Vector3 checkPoint = new Vector3(followPoint.x + dx * t, 0f, followPoint.z + dz * t);
            return distance <= weaponRange || bounds.Contains(checkPoint);
        }

        // PORTED_RVA: 0x46ca3e4
        private static float GetWeaponRange(CharacterModel behaviourOwner, IWeaponStatAmount weaponRangeAmount, CharacterModel target)
        {
            return weaponRangeAmount.Generate(behaviourOwner.Context.Player, behaviourOwner.Weapon, behaviourOwner.WeaponStack);
        }

        // PORTED_RVA: 0x46ca4d4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ca338
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }
            if (!string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return location.Characters.GetItem(behaviourOwner.TargetIndex);
            }
            return null;
        }

        // PORTED_RVA: 0x46ca4d8
        public TargetInWeaponRangeBehaviourNodeCondition()
        {
        }
    }
}
