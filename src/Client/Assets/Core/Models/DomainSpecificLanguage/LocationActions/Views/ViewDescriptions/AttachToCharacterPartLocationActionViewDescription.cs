// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AttachToCharacterPartLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class AttachToCharacterPartLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x46682a0
        // PORTED_RVA: 0x46682a8
        public float PenetrationDepth { get; private set; }

        // PORTED_RVA: 0x46682b0
        public AttachToCharacterPartLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PenetrationDepth = descrNode.GetFloat("penetration_depth", 0.1f);
        }
    }
}
