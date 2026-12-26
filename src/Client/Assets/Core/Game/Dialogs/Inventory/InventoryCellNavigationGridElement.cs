// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCellNavigationGridElement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryCellNavigationGridElement
    {
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController Cell { get; private set; }
        public global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellNavigationGridElement> Neighbours { get; private set; }

        // PORTED_RVA: 0x5059f38
        public InventoryCellNavigationGridElement(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController)
        {
            Cell = cellController;
            Neighbours = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellNavigationGridElement>();
        }
    }
}
