// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WeaponModsItemController
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Inventory.Trader;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Tuple;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class WeaponModsItemController
    {
        private readonly GameManager _manager;
        private readonly InventoryCellController _cellController;
        private readonly TraderInfoController _cellInfo;
        private const string NotEnoughStr = "<color=#FF0000FF>{0}</color>/{1}";
        private const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";

        // PORTED_RVA: 0x508adb4
        public WeaponModsItemController(GameManager manager, InventoryCellController cellController, TraderInfoController cellInfo)
        {
            _manager = manager;
            _cellController = cellController;
            _cellInfo = cellInfo;
        }

        // PORTED_RVA: 0x508ae14
        public bool UpdateInfo(InventoryViewModel inventoryViewModel, CustomTuple<string, int> stackInfo)
        {
            IInventoryCell cellModel = _cellController.CellModel;
            bool isEmpty = cellModel.IsEmpty();
            bool needItem;
            if (stackInfo == null)
            {
                _cellInfo.Init(_manager, inventoryViewModel, null);
                if (!isEmpty)
                {
                    int amount = cellModel.Stack.GetAmount();
                    if (amount > 1)
                    {
                        _cellInfo.SetAmount(amount.ToString());
                    }
                }
                needItem = false;
            }
            else
            {
                int needAmount = stackInfo.Item2;
                string stackId = stackInfo.Item1;
                InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                string format;
                if (!isEmpty && cellModel.Stack.Id == stackId)
                {
                    int currentAmount = cellModel.Stack.GetAmount();
                    needItem = false;
                    format = currentAmount >= needAmount ? EnoughStr : NotEnoughStr;
                }
                else
                {
                    format = NotEnoughStr;
                    needItem = true;
                }
                _cellInfo.Init(_manager, inventoryViewModel, stackView);
                int hasAmount = !needItem ? cellModel.Stack.GetAmount() : 0;
                _cellInfo.SetAmount(string.Format(format, hasAmount, needAmount));
            }
            _cellInfo.SetActive(isEmpty);
            return needItem;
        }

        // PORTED_RVA: 0x508b828
        public void Dispose()
        {
            if (_cellController != null)
            {
                _cellController.Dispose();
            }
            if (_cellInfo != null)
            {
                _cellInfo.Dispose();
            }
        }
    }
}
