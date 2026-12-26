// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragAndDropCellController
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class DragAndDropCellController : DragAndDropCellControllerBase
    {
        // PORTED_RVA: 0x50374b0
        public override void Init(InventoryCellContainer targetContainer)
        {
            Container.Icon.enabled = true;
            Container.Icon.sprite = targetContainer.Icon.sprite;
            Container.Icon.SetPreparedColor(targetContainer.Icon.color);
            Container.Icon.material = targetContainer.Icon.material;
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x50375a8
        public DragAndDropCellController()
        {
        }
    }
}
