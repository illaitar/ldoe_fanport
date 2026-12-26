// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.TurretInventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class TurretInventoryCellController : ControllerBase
    {
        [Space]
        public InventoryCellController CellController;
        public Button UseButton;
        private GameManager _manager;
        private InventoryViewModel _inventoryViewModel;
        private BuilderTurretCellViewDescription _view;
        private CharacterModel _turetCharacter;
        private IInventoryCell _inventoryCell;
        private IActionDescription _action;
        private Arguments _arguments;

        // PORTED_RVA: 0x5155d08
        public TurretInventoryCellController()
        {
        }

        // PORTED_RVA: 0x5154558
        public void Init(GameManager manager, InventoryViewModel inventoryViewModel, CharacterModel turetCharacter, BuilderTurretCellViewDescription view)
        {
            _view = view;
            _turetCharacter = turetCharacter;
            _inventoryViewModel = inventoryViewModel;
            _manager = manager;

            _inventoryCell = _turetCharacter.Inventories.InventoryParts[_view.InventoryIndex].Cells[_view.InvetoryCell];
            _inventoryCell.Changed += OnInventoryCellChanged;

            CellController.Init(_manager, _inventoryViewModel, _turetCharacter.Inventories, _inventoryCell, _view.InventoryIndex, _view.InvetoryCell);
            CellController.SetActive(true);
            _inventoryViewModel.AddSlot(_inventoryCell, CellController);

            _action = _manager.References.Actions[_view.ActionId];
            _arguments = new Arguments();
            _arguments.AddEntity("character", _turetCharacter);

            UseButton.onClick.AddListener(OnUseButtonClick);
            UpdateButton();
        }

        // PORTED_RVA: 0x51559ac
        private void OnInventoryCellChanged(IInventoryCell cell)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x5155300
        public void UpdateButton()
        {
            UseButton.interactable = _action.Check(_manager.Player, _arguments);
        }

        // PORTED_RVA: 0x51559b0
        private void OnUseButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_fuel");
            if (!_action.Check(_manager.Player, _arguments))
            {
                return;
            }

            _action.Make(_manager.Player, _arguments);
            _manager.AnalyticsManager.SendGasolineUseOnFurniture(_turetCharacter.AvatarDescription.Id, 1);
            UpdateButton();
        }

        // PORTED_RVA: 0x5155b7c
        public override void Dispose()
        {
            UseButton.onClick.RemoveListener(OnUseButtonClick);
            if (_inventoryViewModel == null || _inventoryCell == null)
            {
                return;
            }

            _inventoryCell.Changed -= OnInventoryCellChanged;
            CellController.Dispose();
            _inventoryViewModel.RemoveSlot(_inventoryCell);
        }
    }
}
