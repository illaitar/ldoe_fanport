// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ChargeThrowItemsLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ChargeThrowItemsLocationActionViewDescription : ChargeWeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x4668fdc
        public string ChargeAnimation { get; }

        // PORTED_RVA: 0x4668fe4
        public int ChargeAnimationIndex { get; }

        // PORTED_RVA: 0x4668fec
        public bool HideProjectileTelegraphs { get; }

        // PORTED_RVA: 0x4668ff4
        public string ProjectileAreaPrefabId { get; }

        // PORTED_RVA: 0x4668ffc
        public float ProjectileRadius { get; }

        // PORTED_RVA: 0x4669004
        public string ThrowSound { get; }

        // PORTED_RVA: 0x466900c
        public string CollisionSound { get; }

        // PORTED_RVA: 0x4669014
        public ChargeThrowItemsLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChargeAnimation = descrNode.GetString("charge_animation", "ActionRage");
            ChargeAnimationIndex = descrNode.GetInt("charge_animation_index", 1);
            HideProjectileTelegraphs = descrNode.GetBool("hide_projectile_telegraphs");
            ProjectileAreaPrefabId = descrNode.GetString("projectile_area_prefab_id", "circle_area_field");
            ProjectileRadius = descrNode.GetFloat("projectile_radius");
            ThrowSound = descrNode.GetString("throw_sound", string.Empty);
            CollisionSound = descrNode.GetString("collision_sound", string.Empty);
        }
    }
}
