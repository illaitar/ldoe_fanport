// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.WeaponPerkDistanceChecker
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Property;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class WeaponPerkDistanceChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606e518
        public WeaponPerkDistanceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606e51c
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
            Vector3 ownerPosition = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 targetPosition = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            PlayerPerks.PlayerPerks perks = context.Player.Get<PlayerPerks.PlayerPerks>("perks");
            PlayerPerkSlots perkSlots = context.Player.Get<PlayerPerkSlots>("perk_slots");
            string currentPerkId = perkSlots["weapon"].CurrentPerkId;
            PlayerWeaponPerkDescription perkDescription = (PlayerWeaponPerkDescription)perks[currentPerkId].Description;
            Vector3 delta = ownerPosition - targetPosition;
            float distance = perkDescription.Distance;
            float sqrMagnitude = delta.sqrMagnitude;
            if (sqrMagnitude > distance * distance)
            {
                float magnitude = Mathf.Sqrt(sqrMagnitude);
                Vector3 point = targetPosition + delta * ((magnitude - distance) / magnitude);
                Bounds bounds = target.GetProperty<ActualProperty<Bounds>>("bounds").Value;
                return !bounds.Contains(point);
            }
            return false;
        }
    }
}
