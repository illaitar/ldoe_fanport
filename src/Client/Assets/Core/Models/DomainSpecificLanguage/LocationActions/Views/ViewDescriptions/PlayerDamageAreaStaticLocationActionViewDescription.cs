// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PlayerDamageAreaStaticLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PlayerDamageAreaStaticLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ca10
        public string EffectPath { get; }

        // PORTED_RVA: 0x466ca18
        public string DamageSound { get; }

        // PORTED_RVA: 0x466ca20
        public string Sound { get; }

        // PORTED_RVA: 0x4669f10
        public PlayerDamageAreaStaticLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectPath = descrNode.GetString("effect_path", string.Empty);
            DamageSound = descrNode.GetString("damage_sound", string.Empty);
            Sound = descrNode.GetString("sound", string.Empty);
        }

        // PORTED_RVA: 0x466ca28
        private void DebugAddressables()
        {
        }
    }
}
