// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LadderClimbingLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class LadderClimbingLocationActionViewDescription : ProcessLocationActionViewDescription
    {
        // PORTED_RVA: 0x466b428
        public float VignetteInDuration { get; }

        // PORTED_RVA: 0x466b430
        public float VignetteOutDuration { get; }

        // PORTED_RVA: 0x466b438
        public LadderClimbingLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            VignetteInDuration = descrNode.GetFloat("vignette_in_duration");
            VignetteOutDuration = descrNode.GetFloat("vignette_out_duration");
        }
    }
}
