// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.WorkbenchDragBoxController
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class WorkbenchDragBoxController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Inventory.HardMode.WorkbenchStackDropContainer Container;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _cell;
        private global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x50c6a44
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            _manager = manager;
            _cell = cell;
            if (_cell.IsEmpty())
            {
                OnStackRemoved(_cell, null);
            }
            else
            {
                OnStackAdded(_cell, _cell.Stack);
            }
            Attach();
        }

        // PORTED_RVA: 0x50c6d70
        private void Attach()
        {
            _cell.StackAdded += OnStackAdded;
            _cell.StackRemoved += OnStackRemoved;
        }

        // PORTED_RVA: 0x50c6b34
        private void OnStackRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            Container.Icon.enabled = false;
            Container.Amount.gameObject.SetActive(true);
        }

        // PORTED_RVA: 0x50c6b7c
        private void OnStackAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            Container.Icon.enabled = true;
            Container.Amount.enabled = false;
            Container.Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_cell.Stack.Id].Sprite);
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x50c6f18
        private void Detach()
        {
            _cell.StackAdded -= OnStackAdded;
            _cell.StackRemoved -= OnStackRemoved;
        }

        // PORTED_RVA: 0x50c70c0
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x50c70c4
        public WorkbenchDragBoxController()
        {
        }
    }
}
