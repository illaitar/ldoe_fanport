// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageDialog
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Content;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class FuelStorageDialog : DialogController
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;
        private FuelStorageDialogContainer _container;
        private readonly List<FuelStorageTransportController> _transportControllers = new List<FuelStorageTransportController>();
        private FuelStorageButtonsController _buttonsController;
        private FuelStorageController _storageController;

        // PORTED_RVA: 0x5043124
        public override string DialogId => "fuel_storage_dialog";

        // PORTED_RVA: 0x5043164
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x504317c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5043180
        protected override void OnShow()
        {
            _container = _inventoryUiController.Container.Get<FuelStorageDialogContainer>(DialogId);
            ContentView contentView = Manager.References.ContentViews[DialogId];
            FuelStorageDialogDescription description = new FuelStorageDialogDescription(DialogId, contentView.ParamsNode);
            IBuilding building = GetParam<IBuilding>("building");
            ResourceBuildingDescription buildingDescr = (ResourceBuildingDescription)building.Description;
            StructureView structureView = Manager.References.StructureViews[buildingDescr.Id];
            LimitedResource fuelResource = Manager.Player.Resources.Get<LimitedResource>(buildingDescr.ResourceId);
            Arguments fuelBehaviourArguments = new Arguments();
            fuelBehaviourArguments.AddString("storage_resource_id", fuelResource.Id);

            _container.Title.text = LocalizationManager.GetTranslation(structureView.Name);
            _container.Root.SetActive(true);
            ShowInventory();
            BuildAndInitStorageController(description, fuelResource, fuelBehaviourArguments);
            InitButtonsController(description, building, fuelResource, fuelBehaviourArguments);
            BuildAndInitTransportControllers(description, fuelResource);
            Attach();
        }

        // PORTED_RVA: 0x5043804
        private void BuildAndInitStorageController(FuelStorageDialogDescription description, LimitedResource fuelResource, IArguments fuelBehaviourArguments)
        {
            _storageController = new FuelStorageController(Manager, _inventoryUiController, DialogsController.MainSceneController, description, _container, fuelResource, fuelBehaviourArguments);
            _storageController.Activate();
        }

        // PORTED_RVA: 0x50438d0
        private void InitButtonsController(FuelStorageDialogDescription description, IBuilding building, LimitedResource fuelResource, IArguments fuelBehaviourArguments)
        {
            _buttonsController = new FuelStorageButtonsController(Manager, description, _container, building, fuelResource, fuelBehaviourArguments);
            _buttonsController.Activate();
        }

        // PORTED_RVA: 0x5043988
        private void BuildAndInitTransportControllers(FuelStorageDialogDescription description, LimitedResource fuelResource)
        {
            int index = 0;
            foreach (string key in description.Transports.Keys)
            {
                if (_container.Transports.Count <= index)
                {
                    break;
                }

                FuelStorageTransportItemContainer itemContainer = _container.Transports[index];
                FuelStorageTransportDescription transportDescr = description.Transports[key];
                FuelStorageTransportController controller = new FuelStorageTransportController(Manager, fuelResource, transportDescr, itemContainer);
                controller.Activate();
                _transportControllers.Add(controller);
                index++;
            }

            while (index < _container.Transports.Count)
            {
                _container.Transports[index].Root.SetSafeActive(false);
                index++;
            }
        }

        // PORTED_RVA: 0x504378c
        private void ShowInventory()
        {
            _inventoryUiController.Show();
            _inventoryUiController.Container.InventoryUiGo.SetActive(true);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x5043e5c
        private void HideInventory()
        {
            _inventoryUiController.Hide();
            _inventoryUiController.HideTooltip();
            _inventoryUiController.Container.InventoryUiGo.SetActive(false);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5043cc8
        private void Attach()
        {
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x5043ee4
        private void Detach()
        {
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x5043f84
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            HideInventory();
            InnerDispose();
        }

        // PORTED_RVA: 0x5043fc0
        private void InnerDispose()
        {
            Detach();
            _storageController.Deactivate();
            _buttonsController.Deactivate();
            foreach (FuelStorageTransportController controller in _transportControllers)
            {
                controller.Deactivate();
            }
        }

        // PORTED_RVA: 0x5044118
        protected override void OnNativeReturn()
        {
            base.OnNativeReturn();
        }

        // PORTED_RVA: 0x5044120
        protected override void OnDispose()
        {
            if (IsShowed)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x5044130
        public FuelStorageDialog()
        {
        }
    }
}
