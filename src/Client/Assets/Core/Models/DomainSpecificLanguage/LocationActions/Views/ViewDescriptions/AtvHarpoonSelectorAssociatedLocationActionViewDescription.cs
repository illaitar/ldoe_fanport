// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AtvHarpoonSelectorAssociatedLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    internal class AtvHarpoonSelectorAssociatedLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466846c
        public string StackId { get; }

        // PORTED_RVA: 0x4668474
        public string PrefabName { get; }

        // PORTED_RVA: 0x466847c
        public AtvHarpoonSelectorAssociatedLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id", string.Empty);
            PrefabName = descrNode.GetString("prefab_name", string.Empty);
        }
    }
}
