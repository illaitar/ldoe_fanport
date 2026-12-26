// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TrophyBoard.TrophyBoardDialog
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.TrophyBoard
{
    public class TrophyBoardDialog : DialogController
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;
        private TrophyBoardContainer _container;
        private TrophyBoardDialogDescription _description;
        private string _trophyBoardId;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventories _inventories;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x508eeb8
        public override string DialogId => "trophy_board_dialog";

        // PORTED_RVA: 0x508eef8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x508ef10
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x508ef14
        protected override void OnShow()
        {
            _description = GetDescription();
            _container = _inventoryUiController.Container.Get<TrophyBoardContainer>(DialogId);
            _container.Root.SetSafeActive(true);
            FillContent();
            _inventoryUiController.Show();
            _inventoryUiController.Container.InventoryUiGo.SetActive(true);
            _inventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, _inventoryUiController);
            _inventories = GetParam<IInventories>("inventories");
            _cell = _inventories.InventoryParts[0].Cells[0];
            _container.Cell.Init(Manager, _inventoryUiController.InventoryViewModel, _inventories, _cell, 0, 0);
            _container.Cell.SetActive(true);
            _container.Cell.Container.Root.SetSafeActive(true);
            _container.Cell.SetEnabled(true);
            _inventoryUiController.InventoryViewModel.AddSlot(_cell, _container.Cell);
            Attach();
        }

        // PORTED_RVA: 0x508f574
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _inventories.StackAdded += OnFishAdded;
        }

        // PORTED_RVA: 0x508f6dc
        private void Detach()
        {
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _inventories.StackAdded -= OnFishAdded;
        }

        // PORTED_RVA: 0x508f34c
        private TrophyBoardDialogDescription GetDescription()
        {
            _trophyBoardId = GetParam<string>("trophy_board_id");
            return new TrophyBoardDialogDescription(DialogId, Manager.References.ContentViews[DialogId].ParamsNode.GetNode(_trophyBoardId));
        }

        // PORTED_RVA: 0x508f484
        private void FillContent()
        {
            _container.Title.Term = _description.Title;
            _container.Description.Term = _description.Description;
            _container.IconForDescription.sprite = Manager.LoadManager.GetSprite(_description.SpriteForDescription);
            _container.Cell.Container.IconDefaultSprite = Manager.LoadManager.GetSprite(_description.SpriteForCell);
        }

        // PORTED_RVA: 0x508f994
        private void OnFishAdded(IInventoryCell cell, IInventoryStack stack)
        {
            Manager.AnalyticsManager.CustomTrack(true, true, "builder", "trophy_board_fish", _trophyBoardId, 1, stack.Id);
        }

        // PORTED_RVA: 0x508faa4
        protected override void OnHide()
        {
            InnerDispose();
            _container.Root.SetSafeActive(false);
            _inventoryUiController.Hide();
            _inventoryUiController.Container.InventoryUiGo.SetActive(false);
            _inventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x508fbb8
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x508fb38
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            _inventoryUiController.InventoryViewModel.RemoveSlot(_cell);
            _container.Cell.Dispose();
        }

        // PORTED_RVA: 0x508fbc0
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x508fbd0
        public TrophyBoardDialog()
        {
        }
    }
}
