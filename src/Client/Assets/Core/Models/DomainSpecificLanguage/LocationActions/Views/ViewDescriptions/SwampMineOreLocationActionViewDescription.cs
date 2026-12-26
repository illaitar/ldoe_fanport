// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.SwampMineOreLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class SwampMineOreLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466e9fc
        public string Sound { get; }

        // PORTED_RVA: 0x466ea04
        public SwampMineOreLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
        }
    }
}
