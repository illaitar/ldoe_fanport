// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.PcInventoryContextMenuController
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class PcInventoryContextMenuController : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.PcInventoryContextMenuContainer Container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private global::UnityEngine.Canvas _rootCanvas;
        private global::UnityEngine.Vector3 _offset;

        // PORTED_RVA: 0x4ca3f88
        public void Init(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::UnityEngine.Vector3 offset, global::UnityEngine.Canvas rootCanvas)
        {
            _inventoryViewModel = inventoryViewModel;
            _rootCanvas = rootCanvas;
            _offset = offset;
            _inventoryViewModel.CurrentSelected.Selected += OnCellSelected;
            _inventoryViewModel.CurrentContextMenu.Selected += OnContextMenuSelected;
            _inventoryViewModel.CurrentDragBegin.Selected += OnBeginDrag;
        }

        // PORTED_RVA: 0x4ca412c
        private void OnCellSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell olditem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
            if (newitem == null)
            {
                SetSelfActive(false);
            }
        }

        // PORTED_RVA: 0x4ca4170
        private void OnBeginDrag(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell olditem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
            SetSelfActive(false);
        }

        // PORTED_RVA: 0x4ca4178
        private void OnContextMenuSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell olditem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
            if (newitem != null)
            {
                CalculatePositionRelativeToCell(Container.Root, newitem, _offset);
            }
            SetSelfActive(newitem != null);
        }

        // PORTED_RVA: 0x4ca41c8
        private void CalculatePositionRelativeToCell(global::UnityEngine.RectTransform root, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem, global::UnityEngine.Vector3 offsetFromJsonConfig)
        {
            global::UnityEngine.RectTransform cellTransform = _inventoryViewModel.Slots[newitem].Container.Transform;
            global::UnityEngine.Vector3[] cellWorldCorners = new global::UnityEngine.Vector3[4];
            global::UnityEngine.Vector3[] rootWorldCorners = new global::UnityEngine.Vector3[4];
            cellTransform.GetWorldCorners(cellWorldCorners);
            root.GetWorldCorners(rootWorldCorners);
            global::UnityEngine.Vector3 cellCenter = GetWorldCenterOfRect(cellWorldCorners);
            global::UnityEngine.Vector2 cellSize = GetWorldWidthAndHeightOfRect(cellWorldCorners);
            global::UnityEngine.Vector2 rootSize = GetWorldWidthAndHeightOfRect(rootWorldCorners);
            bool exceeds = global::Extensions.StringExtensionCanvasExtension.ExceedsRectTransformOnXAxis(root, _rootCanvas.transform as global::UnityEngine.RectTransform);
            float halfCellWidth = cellSize.x * 0.5f;
            float halfRootWidth = rootSize.x * 0.5f;
            float x = exceeds
                ? cellCenter.x - halfCellWidth - halfRootWidth
                : cellCenter.x + halfCellWidth + halfRootWidth;
            root.transform.position = new global::UnityEngine.Vector3(x + offsetFromJsonConfig.x, cellCenter.y + offsetFromJsonConfig.y, cellCenter.z + offsetFromJsonConfig.z);
        }

        // PORTED_RVA: 0x4ca43ec
        private global::UnityEngine.Vector3 GetWorldCenterOfRect(global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Vector3> worldCorners)
        {
            global::UnityEngine.Vector2 size = GetWorldWidthAndHeightOfRect(worldCorners);
            global::UnityEngine.Vector3 bottomLeft = worldCorners[0];
            return new global::UnityEngine.Vector3(size.x * 0.5f + bottomLeft.x, size.y * 0.5f + bottomLeft.y, bottomLeft.z);
        }

        // PORTED_RVA: 0x4ca44bc
        private global::UnityEngine.Vector2 GetWorldWidthAndHeightOfRect(global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Vector3> worldCorners)
        {
            float height = global::UnityEngine.Mathf.Abs(worldCorners[0].y - worldCorners[1].y);
            float width = global::UnityEngine.Mathf.Abs(worldCorners[1].x - worldCorners[2].x);
            return new global::UnityEngine.Vector2(width, height);
        }

        // PORTED_RVA: 0x4ca413c
        private void SetSelfActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.Root.gameObject, isActive);
        }

        // PORTED_RVA: 0x4ca463c
        public void Dispose()
        {
            _inventoryViewModel.CurrentSelected.Selected -= OnCellSelected;
            _inventoryViewModel.CurrentContextMenu.Selected -= OnContextMenuSelected;
            _inventoryViewModel.CurrentDragBegin.Selected -= OnBeginDrag;
        }

        // PORTED_RVA: 0x4ca4788
        public PcInventoryContextMenuController()
        {
        }
    }
}
