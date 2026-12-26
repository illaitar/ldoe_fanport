// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportDialogBase
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public abstract class TransportDialogBase : DialogController, ICancelHandler, IEventSystemHandler
    {
        private const int _cellsContForScroll = 10;
        public InventoryUiController InventoryUiController;
        protected TransportContainerBase _container;
        private InventoryViewModel _inventoryViewModel;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventoryCell _fuelCell;
        protected TransportModel _transportModel;
        protected BattleController _battleController;
        protected CharacterModel _characterModel;
        private bool _isSelfVehicle;

        protected abstract string GetStatsDialogId();

        // PORTED_RVA: 0x5083184
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x50831a0
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50814f8
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<TransportContainerBase>(DialogId);
            _battleController = (BattleController)DialogsController.SceneController;
            _characterModel = Player.Character;
            InventoryUiController.Show();
            InventoryUiController.Container.Root.gameObject.SetActive(true);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(true);
            InventoryUiController.Container.BottomButtonsLayout.State = 1;
            _container.Root.SetActive(true);
            _transportModel = GetParam<TransportModel>("transport_model");
            _isSelfVehicle = GetParam<bool>("is_self");
            _fuelCell = _transportModel.FuelCell;
            _container.FuelCell.Init(Manager, _inventoryViewModel, _transportModel.Slots, _fuelCell, 0, 1);
            _container.FuelCell.SetActive(true);
            _inventoryViewModel.AddSlot(_fuelCell, _container.FuelCell);
            if (_container.ModuleCell != null)
            {
                for (int i = 0; i < _transportModel.ModuleBox.Cells.Length && i < _container.ModuleCell.Length; i++)
                {
                    _container.ModuleCell[i].Init(Manager, _inventoryViewModel, _transportModel.Slots, _transportModel.ModuleBox.Cells[i], 0, i + 3);
                    _container.ModuleCell[i].SetActive(true);
                    _inventoryViewModel.AddSlot(_transportModel.ModuleBox.Cells[i], _container.ModuleCell[i]);
                }
            }
            if (_container.MotorcycleState != null)
            {
                string transportType = _transportModel.TransportType;
                _container.MotorcycleState.State = transportType == "motorcycle" || transportType == "atv" ? 1 : 0;
            }
            _container.LevelLabel.text = (_transportModel.Resources.Get<IExperienceResource>("experience").CurrentLevelIndex + 1).ToString();
            int slotIndex = 0;
            for (int partIndex = 0; partIndex < _transportModel.Inventories.InventoryParts.Count; partIndex++)
            {
                IInventory part = _transportModel.Inventories.InventoryParts[partIndex];
                for (int cellIndex = 0; cellIndex < part.Cells.Count; cellIndex++)
                {
                    IInventoryCell cell = part.Cells[cellIndex];
                    InventoryCellController cellController = _container.TransportInventory[slotIndex];
                    cellController.Init(Manager, _inventoryViewModel, _transportModel.Inventories, cell, partIndex, cellIndex, _cellsContForScroll);
                    cellController.SetActive(true);
                    _inventoryViewModel.AddSlot(cell, cellController);
                    slotIndex++;
                }
            }
            for (; slotIndex < _container.TransportInventory.Count; slotIndex++)
            {
                _container.TransportInventory[slotIndex].SetActive(false);
            }
            Arguments minFuelArgs = new Arguments();
            minFuelArgs.AddEntity("player", Player);
            minFuelArgs.AddEntity("location", _battleController.Location);
            minFuelArgs.AddEntity("character", _characterModel);
            if (_transportModel.TransportDescription.MinFuelRequired.Check(Player, minFuelArgs))
            {
                _container.MinFuelTransform.gameObject.SetSafeActive(true);
                _container.MinFuelTransform.anchoredPosition = new Vector2(_transportModel.FuelMin / (float)_transportModel.Fuel.Maximum * _container.FuelBarTransform.rect.width, _container.MinFuelTransform.anchoredPosition.y);
            }
            else
            {
                _container.MinFuelTransform.gameObject.SetSafeActive(false);
            }
            OnTransportHealthChanged(_transportModel.Health, 0.0, _transportModel.Health.GetAmount());
            SetupFuelButtons();
            InventoryButtonsHandlerLootInventoriesParams lootParams = new InventoryButtonsHandlerLootInventoriesParams(_transportModel.Inventories, true, true, true, true);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, lootParams, true, string.Empty, _container.InventoryScroll);
            TransportView transportView = Manager.References.TransportViews[_transportModel.TransportDescription.Id];
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(transportView.Name);
            UpdateFuelInfo();
            _container.InfoButton.gameObject.SetSafeActive(_isSelfVehicle && HasStatsDescription());
            AttachButtons();
            AttachModelEvent();
        }

        // PORTED_RVA: 0x5082644
        protected override void OnHide()
        {
            DetachButtons();
            DetachModelEvent();
            _buttonsHandler.Dispose();
            _container.FuelCell.Dispose();
            for (int i = 0; i < _container.ModuleCell.Length; i++)
            {
                _container.ModuleCell[i].Dispose();
            }
            for (int i = 0; i < _transportModel.ModuleBox.Cells.Length; i++)
            {
                _inventoryViewModel.RemoveSlot(_transportModel.ModuleBox.Cells[i]);
            }
            _inventoryViewModel.RemoveSlot(_fuelCell);
            foreach (InventoryCellController cellController in _container.TransportInventory)
            {
                if (cellController.IsInitialized)
                {
                    _inventoryViewModel.RemoveSlot(cellController.CellModel);
                }
                cellController.Dispose();
            }
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.Root.gameObject.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
            InventoryUiController.Container.BottomButtonsLayout.State = 0;
            _battleController = null;
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5081068
        protected override void OnDispose()
        {
            StopAllCoroutines();
            DetachButtons();
            DetachModelEvent();
            InnerDispose();
            _battleController = null;
        }

        // PORTED_RVA: 0x5084858
        private void InnerDispose()
        {
            _container = null;
        }

        // PORTED_RVA: 0x508311c
        protected void OnCloseClick()
        {
            StopAllCoroutines();
            CloseDialog();
        }

        // PORTED_RVA: 0x5084514
        protected override void OnNativeReturn()
        {
            StopAllCoroutines();
            CloseDialog();
        }

        // PORTED_RVA: 0x5084534
        public void OnCancel(BaseEventData eventData)
        {
            StopAllCoroutines();
            CloseDialog();
        }

        // PORTED_RVA: 0x50831b8
        private void OnTransportHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            float max = ((LimitedResource)resource).Maximum;
            double amount = resource.GetAmount();
            _container.HpBarImage.fillAmount = (float)(amount / (double)max);
            _container.HpText.text = string.Format("{0}/{1}", amount, max);
        }

        // PORTED_RVA: 0x5083370
        private void SetupFuelButtons()
        {
            if (!_fuelCell.IsEmpty())
            {
                bool isAddFuel = _transportModel.IsAddFuelBehaviour();
                bool canFuel = _transportModel.CheckAvailableToFuel(Player, _transportModel);
                _container.PourOnButton.ChangeInteractable(isAddFuel && canFuel);
                _container.PourOffButton.Button.interactable = canFuel && !isAddFuel;
            }
            else
            {
                _container.PourOnButton.ChangeInteractable(false);
                _container.PourOffButton.Button.interactable = false;
            }
        }

        // PORTED_RVA: 0x50834bc
        private void UpdateFuelInfo()
        {
            double amount = _transportModel.Fuel.GetAmount();
            float max = _transportModel.Fuel.Maximum;
            _container.FuelBarIcon.fillAmount = (float)(amount / (double)max);
            _container.FuelText.text = string.Format("{0}/{1}", (int)amount, (int)max);
        }

        // PORTED_RVA: 0x508360c
        private bool HasStatsDescription()
        {
            if (_transportModel == null)
            {
                return false;
            }
            if (!Manager.References.ContentViews.TryGetValue("transport_mods", out ContentView view))
            {
                return false;
            }
            return view.ParamsNode.ContainsKey(_transportModel.Id);
        }

        // PORTED_RVA: 0x508373c
        private void AttachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(OnCloseClick);
            _container.PourOnButton.Button.onClick.AddListener(UseFuel);
            _container.PourOffButton.Button.onClick.AddListener(UseFuel);
            _container.InfoButton.onClick.AddListener(OnInfoButtonClicked);
        }

        // PORTED_RVA: 0x50838e8
        private void AttachModelEvent()
        {
            _transportModel.ModuleBox.StackAdded += OnModuleAdded;
            _transportModel.Slots.InventoryChanged += SlotsInventoryChanged;
            _transportModel.Inventories.InventoryChanged += TransportInventoryChanged;
            _transportModel.Fuel.AmountChanged += FuelOnChanged;
            _transportModel.Health.AmountChanged += OnTransportHealthChanged;
            _characterModel.Inventories.InventoryChanged += CharacterInventoryChanged;
        }

        // PORTED_RVA: 0x5083cb8
        private void DetachButtons()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            if (_container != null)
            {
                _container.PourOnButton.Button.onClick.RemoveListener(UseFuel);
                _container.PourOffButton.Button.onClick.RemoveListener(UseFuel);
                _container.InfoButton.onClick.RemoveListener(OnInfoButtonClicked);
            }
        }

        // PORTED_RVA: 0x5083eb0
        private void DetachModelEvent()
        {
            if (_transportModel != null)
            {
                _transportModel.ModuleBox.StackAdded -= OnModuleAdded;
                _transportModel.Slots.InventoryChanged -= SlotsInventoryChanged;
                _transportModel.Inventories.InventoryChanged -= TransportInventoryChanged;
                _transportModel.Fuel.AmountChanged -= FuelOnChanged;
                _transportModel.Health.AmountChanged -= OnTransportHealthChanged;
            }
            if (_characterModel != null)
            {
                _characterModel.Inventories.InventoryChanged -= CharacterInventoryChanged;
            }
        }

        // PORTED_RVA: 0x5084298
        private void OnInfoButtonClicked()
        {
            if (!_isSelfVehicle || !HasStatsDescription())
            {
                return;
            }
            IModalWindow modal = Manager.ModelView.DialogsModel.OverlayDialogs.Get(GetStatsDialogId());
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "transport_id", _transportModel.Id }
            };
            modal.SetupParams(args);
            modal.Show();
        }

        // PORTED_RVA: 0x5084488
        private void UseFuel()
        {
            Manager.SoundManager.PlaySound("sounds/interface/fuel");
            _transportModel.UseFuel(Player, _transportModel);
            SetupFuelButtons();
        }

        // PORTED_RVA: 0x5084504
        private void SlotsInventoryChanged(IInventories inventories)
        {
            SetupFuelButtons();
        }

        // PORTED_RVA: 0x5084508
        private void TransportInventoryChanged(IInventories inventories)
        {
            SetupFuelButtons();
        }

        // PORTED_RVA: 0x508450c
        private void CharacterInventoryChanged(IInventories inventories)
        {
            SetupFuelButtons();
        }

        // PORTED_RVA: 0x5084510
        private void FuelOnChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateFuelInfo();
        }

        // PORTED_RVA: 0x5084554
        private void OnModuleAdded(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_transportModel.TransportDescription.SendAdditionalAnalytics)
            {
                return;
            }
            if (_transportModel.TransportType == "atv")
            {
                Dictionary<string, object> data = new Dictionary<string, object>
                {
                    { "value_2", (_transportModel.TransportLevelIndex + 1).ToString() }
                };
                Manager.AnalyticsManager.CustomTrack(true, true, "atv", "use_atv_equip", stack.Id, 1, Manager.LocationsManager.GetCurrentLocationId(), data);
                return;
            }
            Dictionary<string, object> chopperData = new Dictionary<string, object>
            {
                { "value_2", _transportModel.TransportLevelIndex.ToString() }
            };
            Manager.AnalyticsManager.CustomTrack(true, true, _transportModel.TransportDescription.AnalyticsId, "use_chopper_equip", stack.Id, 1, Manager.LocationsManager.GetCurrentLocationId(), chopperData);
        }

        // PORTED_RVA: 0x50829e8
        protected TransportDialogBase()
        {
        }
    }
}
