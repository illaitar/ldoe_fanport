// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LocationActionViewDescriptionBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public abstract class LocationActionViewDescriptionBase : TypedDescription
    {
        // PORTED_RVA: 0x4667fe8
        protected LocationActionViewDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
