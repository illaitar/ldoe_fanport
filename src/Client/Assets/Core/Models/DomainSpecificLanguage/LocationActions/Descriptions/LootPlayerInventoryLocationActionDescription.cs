// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LootPlayerInventoryLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class LootPlayerInventoryLocationActionDescription : LocationActionDescriptionBase
    {
        public string Inventory
        {
            // PORTED_RVA: 0x45de3a0
            get;
        }

        // PORTED_RVA: 0x45de3a8
        public LootPlayerInventoryLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventory = descrNode.GetString("inventory", string.Empty);
        }
    }
}
