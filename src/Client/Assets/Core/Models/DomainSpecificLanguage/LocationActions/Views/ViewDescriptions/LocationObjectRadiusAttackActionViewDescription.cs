// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LocationObjectRadiusAttackActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class LocationObjectRadiusAttackActionViewDescription : LocationActionViewDescriptionBase
    {
        public readonly string EffectSfx;
        public readonly string Sound;
        public readonly bool HideTelegraphs;

        // PORTED_RVA: 0x466b7e0
        public LocationObjectRadiusAttackActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectSfx = descrNode.GetString("effect_sfx", string.Empty);
            Sound = descrNode.GetString("sound", string.Empty);
            HideTelegraphs = descrNode.GetBool("hide_telegraphs", true);
        }

        // PORTED_RVA: 0x466b8f4
        private void DebugAddressables()
        {
        }
    }
}
