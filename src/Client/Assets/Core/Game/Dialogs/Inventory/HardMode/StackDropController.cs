// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.StackDropController
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class StackDropController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IDropHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        protected global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel InventoryViewModel;
        private global::System.Collections.Generic.HashSet<string> _inputStackIds;
        private global::System.Predicate<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> _checkPredicate;

        public event global::System.Action<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> OnDropStack;
        public event global::System.Action<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> OnFailDropStack;
        public event global::System.Action<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> OnDragBegin;
        public event global::System.Action OnDragEnd;

        public bool Locked { get; set; }

        // PORTED_RVA: 0x50c2ab0
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::System.Collections.Generic.List<string> inputStackIds, global::System.Predicate<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> checkPredicate = default)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _inputStackIds = new global::System.Collections.Generic.HashSet<string>(inputStackIds);
            InventoryViewModel = inventoryUiController.InventoryViewModel;
            _checkPredicate = checkPredicate;
            InventoryViewModel.CurrentDragBegin.Selected += CallDragBegin;
            InventoryViewModel.CurrentDragEnd.Selected += CallDragEnd;
        }

        // PORTED_RVA: 0x50c567c
        private void CallDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell olditem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
            if (CheckStack(newitem))
            {
                OnDragBegin?.Invoke(newitem);
                InnerDragBegin(newitem);
            }
        }

        // PORTED_RVA: 0x50c57a4
        protected virtual void InnerDragBegin(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
        }

        // PORTED_RVA: 0x50c57a8
        private void CallDragEnd(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell olditem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newitem)
        {
            OnDragEnd?.Invoke();
            InnerDragEnd();
        }

        // PORTED_RVA: 0x50c57dc
        protected virtual void InnerDragEnd()
        {
        }

        // PORTED_RVA: 0x50c57e0
        public void OnDrop(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell dragCell = InventoryViewModel.CurrentDragBegin.Item;
            if (CheckStack(dragCell))
            {
                OnDropStack?.Invoke(dragCell);
            }
            else
            {
                OnFailDropStack?.Invoke(dragCell);
            }
        }

        // PORTED_RVA: 0x50c56dc
        private bool CheckStack(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (cell == null || Locked || cell.IsEmpty())
            {
                return false;
            }
            return CheckCellInteract(cell);
        }

        // PORTED_RVA: 0x50c586c
        private bool CheckCellInteract(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (_checkPredicate != null)
            {
                return _checkPredicate(cell.Stack);
            }
            return _inputStackIds.Contains(cell.Stack.Id);
        }

        // PORTED_RVA: 0x50c2f8c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            if (InventoryViewModel != null)
            {
                InventoryViewModel.CurrentDragBegin.Selected -= CallDragBegin;
                InventoryViewModel.CurrentDragEnd.Selected -= CallDragEnd;
            }
            _inputStackIds.Clear();
            OnDropStack = null;
            OnFailDropStack = null;
            OnDragBegin = null;
            OnDragEnd = null;
        }

        // PORTED_RVA: 0x50c3114
        public StackDropController()
        {
            _inputStackIds = new global::System.Collections.Generic.HashSet<string>();
        }
    }
}
