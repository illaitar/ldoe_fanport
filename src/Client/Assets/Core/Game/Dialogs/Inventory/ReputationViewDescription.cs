// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ReputationViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ReputationViewDescription
    {
        public global::System.Collections.Generic.List<string> PriceStackIds
        {
            // PORTED_RVA: 0x5071b4c
            get;
            // PORTED_RVA: 0x5071b54
            private set;
        }

        public string ResourceId
        {
            // PORTED_RVA: 0x5071b5c
            get;
            // PORTED_RVA: 0x5071b64
            private set;
        }

        // PORTED_RVA: 0x5071b6c
        public ReputationViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            PriceStackIds = global::Extensions.RawNodeExtension.GetStringList(descrNode, "price_stack_ids");
            ResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "resource_id", "");
        }
    }
}
