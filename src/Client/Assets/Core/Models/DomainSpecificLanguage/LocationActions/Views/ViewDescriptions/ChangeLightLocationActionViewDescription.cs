// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ChangeLightLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class ChangeLightLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668b70
        public string CurveId { get; }

        // PORTED_RVA: 0x4668b78
        public string LightDataAddressables { get; }

        // PORTED_RVA: 0x4668b80
        public ChangeLightLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CurveId = descrNode.GetString("curve_id", string.Empty);
            LightDataAddressables = descrNode.GetString("light_data_addressables", string.Empty);
        }

        // PORTED_RVA: 0x4668c58
        private void DebugAddressables()
        {
        }
    }
}
