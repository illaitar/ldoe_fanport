// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.PlaceItemLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class PlaceItemLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466c1d0
        // PORTED_RVA: 0x466c1d8
        public string CachedItemId { get; private set; }

        // PORTED_RVA: 0x466c1e0
        public PlaceItemLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CachedItemId = descrNode.GetString("cached_item_id", string.Empty);
        }
    }
}
