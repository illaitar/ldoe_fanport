// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CustomPlaySoundLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class CustomPlaySoundLocationActionViewDescription : PlaySoundLocationActionViewDescription
    {
        // PORTED_RVA: 0x4669870
        public bool ByOwner { get; }

        // PORTED_RVA: 0x4669878
        public bool Is3d { get; }

        // PORTED_RVA: 0x4669880
        public CustomPlaySoundLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Is3d = descrNode.GetBool("is_3d");
            ByOwner = descrNode.GetBool("by_owner");
        }
    }
}
