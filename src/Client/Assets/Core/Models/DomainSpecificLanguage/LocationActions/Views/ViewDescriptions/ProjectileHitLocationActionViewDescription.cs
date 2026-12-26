// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ProjectileHitLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ProjectileHitLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466cb68
        public string EffectPath { get; }

        // PORTED_RVA: 0x466cb70
        public ProjectileHitLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectPath = descrNode.GetString("effect_path", string.Empty);
        }

        // PORTED_RVA: 0x466cc10
        private void DebugAddressables()
        {
        }
    }
}
