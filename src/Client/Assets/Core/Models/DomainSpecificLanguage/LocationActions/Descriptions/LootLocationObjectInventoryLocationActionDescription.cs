// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LootLocationObjectInventoryLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class LootLocationObjectInventoryLocationActionDescription : LocationActionDescriptionBase
    {
        public string InventoryKind
        {
            // PORTED_RVA: 0x45de2fc
            get;
        }

        // PORTED_RVA: 0x45de304
        public LootLocationObjectInventoryLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoryKind = descrNode.GetString("inventory_kind", "default");
        }
    }
}
