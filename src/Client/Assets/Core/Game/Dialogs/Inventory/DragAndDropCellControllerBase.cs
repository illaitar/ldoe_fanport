// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragAndDropCellControllerBase
using Assets.Core.Game.Dialogs.Inventory.Containers;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public abstract class DragAndDropCellControllerBase : ControllerBase
    {
        public InventoryCellContainer Container;

        public abstract void Init(InventoryCellContainer targetContainer);

        // PORTED_RVA: 0x50375b8
        public void SetActive(bool state)
        {
            Container.Root.SetActive(state);
        }

        // PORTED_RVA: 0x50375e0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x50375b0
        protected DragAndDropCellControllerBase()
        {
        }
    }
}
