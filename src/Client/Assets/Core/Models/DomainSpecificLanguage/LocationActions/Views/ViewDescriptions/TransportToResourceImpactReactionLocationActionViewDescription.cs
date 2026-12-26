// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.TransportToResourceImpactReactionLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class TransportToResourceImpactReactionLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ec4c
        public float ImpulseToResource { get; }

        // PORTED_RVA: 0x466ec54
        public TransportToResourceImpactReactionLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ImpulseToResource = descrNode.GetFloat("impulse_to_resource");
        }
    }
}
