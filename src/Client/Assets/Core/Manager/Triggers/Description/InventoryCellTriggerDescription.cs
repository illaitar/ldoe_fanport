// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.InventoryCellTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    public class InventoryCellTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d4508
        // PORTED_RVA: 0x57d4510
        public int CellIndex { get; private set; }

        // PORTED_RVA: 0x57d4518
        // PORTED_RVA: 0x57d4520
        public int InventoryPart { get; private set; }

        // PORTED_RVA: 0x57d4528
        // PORTED_RVA: 0x57d4530
        public string Inventories { get; private set; }

        // PORTED_RVA: 0x57d4538
        public InventoryCellTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventories = descrNode.GetString("inventories", "");
            InventoryPart = descrNode.GetInt("inventory_part", 0);
            CellIndex = descrNode.GetInt("cell_index", 0);
        }
    }
}
