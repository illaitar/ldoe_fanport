// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SilencerWeaponPerkLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SilencerWeaponPerkLocationActionViewDescription : WeaponPerkLocationActionViewDescription
    {
        // PORTED_RVA: 0x466d984
        // PORTED_RVA: 0x466d98c
        public string SilencerSound { get; private set; }

        // PORTED_RVA: 0x466d994
        // PORTED_RVA: 0x466d99c
        public string SilencerSlotId { get; private set; }

        // PORTED_RVA: 0x466d9a4
        // PORTED_RVA: 0x466d9ac
        public string SilencerModuleId { get; private set; }

        // PORTED_RVA: 0x466d9b4
        public SilencerWeaponPerkLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SilencerSound = descrNode.GetString("silencer_sound", string.Empty);
            SilencerSlotId = descrNode.GetString("silencer_slot_id", string.Empty);
            SilencerModuleId = descrNode.GetString("silencer_module_id", string.Empty);
        }
    }
}
