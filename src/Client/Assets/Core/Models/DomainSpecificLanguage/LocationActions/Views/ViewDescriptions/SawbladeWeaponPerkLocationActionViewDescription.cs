// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SawbladeWeaponPerkLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SawbladeWeaponPerkLocationActionViewDescription : WeaponPerkLocationActionViewDescription
    {
        // PORTED_RVA: 0x466d2d0
        // PORTED_RVA: 0x466d2d8
        public string WeaponEndAnimationTrigger { get; private set; }

        // PORTED_RVA: 0x466d2e0
        // PORTED_RVA: 0x466d2e8
        public int EmptySpecialIndex { get; private set; }

        // PORTED_RVA: 0x466d2f0
        public SawbladeWeaponPerkLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WeaponEndAnimationTrigger = descrNode.GetString("weapon_end_animation_trigger", string.Empty);
            EmptySpecialIndex = descrNode.GetInt("empty_special_index", 0);
        }
    }
}
