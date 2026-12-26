// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.VignetteLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class VignetteLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466f31c
        public bool Invert { get; }

        // PORTED_RVA: 0x466f324
        public float Duration { get; }

        // PORTED_RVA: 0x466f32c
        public VignetteLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration", 1f);
            Invert = descrNode.GetBool("invert");
        }
    }
}
