// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.RectangularAttackWithProjectileLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class RectangularAttackWithProjectileLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        public readonly string FlyObjectKey;
        public readonly float ProjectileSpeed;
        public readonly Vector3 ProjectileStartPositionOffset;

        // PORTED_RVA: 0x466ce48
        public RectangularAttackWithProjectileLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FlyObjectKey = descrNode.GetString("fly_object_key", string.Empty);
            ProjectileSpeed = descrNode.GetFloat("projectile_speed");
            ProjectileStartPositionOffset = descrNode.GetVector3("projectile_start_position_offset", Vector3.zero);
        }
    }
}
