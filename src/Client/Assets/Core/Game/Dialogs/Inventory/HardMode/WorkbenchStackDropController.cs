// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.WorkbenchStackDropController
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class WorkbenchStackDropController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IDropHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        public global::Assets.Core.Game.Dialogs.Inventory.HardMode.WorkbenchStackDropContainer Container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _cell;
        private string _stackId;
        private int _maxAmount;
        private global::Assets.Core.Manager.GameManager _manager;

        public event global::System.Action OnDrag;
        public event global::System.Action OnInputCellChange;

        // PORTED_RVA: 0x50c7344
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, int maxAmount, string stackId)
        {
            _manager = manager;
            _maxAmount = maxAmount;
            _stackId = stackId;
            _cell = cell;
            _inventoryViewModel = inventoryUiController.InventoryViewModel;
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50c73e4
        private void Attach()
        {
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x50c74d4
        private void Detach()
        {
            _cell.Changed -= OnCellChanged;
        }

        // PORTED_RVA: 0x50c75c8
        private void OnCellChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50c75cc
        public void SetMaxAmount(int maxAmount)
        {
            _maxAmount = maxAmount;
            UpdateView();
        }

        // PORTED_RVA: 0x50c75d4
        public void OnDrop(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            MigrateStacks();
            UpdateView();
        }

        // PORTED_RVA: 0x50c73c4
        private void UpdateView()
        {
            UpdateLabel();
            UpdateIcon();
            SetIcon();
        }

        // PORTED_RVA: 0x50c8284
        private void UpdateIcon()
        {
            float alpha = _cell.Stack != null && _cell.Stack.GetAmount() > 0 ? 1f : 0.5f;
            global::Assets.Core.Extensions.UiExtension.SetAlpha(Container.Icon, alpha);
        }

        // PORTED_RVA: 0x50c8434
        private void SetIcon()
        {
            Container.Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_stackId].Sprite);
            Container.Amount.gameObject.SetActive(_maxAmount > 0);
        }

        // PORTED_RVA: 0x50c7e04
        private void UpdateLabel()
        {
            if (_cell.Stack == null || _cell.Stack.GetAmount() < _maxAmount)
            {
                Container.Amount.text = string.Format("<color=#ff3434>{0}</color>/{1}", _cell.Stack == null ? 0 : _cell.Stack.GetAmount(), _maxAmount);
            }
            else
            {
                Container.Amount.text = string.Format("{0}/{1}", _cell.Stack == null ? 0 : _cell.Stack.GetAmount(), _maxAmount);
            }
        }

        // PORTED_RVA: 0x50c75ec
        private void MigrateStacks()
        {
            if (_inventoryViewModel != null && _inventoryViewModel.CurrentDragBegin != null && _inventoryViewModel.CurrentDragBegin.Item != null)
            {
                global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell dragCell = _inventoryViewModel.CurrentDragBegin.Item;
                if (_stackId != dragCell.Stack.Id)
                {
                    return;
                }
                int dragAmount = dragCell.Stack.GetAmount();
                int cellAmount = _cell.Stack == null ? 0 : _cell.Stack.GetAmount();
                int overflow = global::System.Math.Max(0, cellAmount + dragAmount - _maxAmount);
                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack targetStack;
                if (_cell.Stack == null)
                {
                    targetStack = dragCell.Stack.Clone();
                    targetStack.ChangeAmount(-targetStack.GetAmount());
                }
                else
                {
                    CallOnInputCellChange();
                    targetStack = _cell.Stack;
                }
                int transferAmount = dragAmount - overflow;
                dragCell.Stack.ChangeAmount(-transferAmount);
                targetStack.ChangeAmount(transferAmount);
                CallDrag();
                if (_cell.Stack == null)
                {
                    CallOnInputCellChange();
                    _cell.Add(targetStack);
                }
            }
        }

        // PORTED_RVA: 0x50c84fc
        private void CallOnInputCellChange()
        {
            OnInputCellChange?.Invoke();
        }

        // PORTED_RVA: 0x50c8518
        private void CallDrag()
        {
            OnDrag?.Invoke();
        }

        // PORTED_RVA: 0x50c8534
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x50c8538
        public WorkbenchStackDropController()
        {
        }
    }
}
