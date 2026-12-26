// PORTED_CLASS: Assets.Core.Game.Dialogs.Robodog.RobodogDialog
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Resources;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Robodog
{
    public class RobodogDialog : DialogController
    {
        private const string InfoFirstOpenPrefKey = "robodog_inventory_first_open_show_info_dialog";
        public InventoryUiController InventoryUiController;
        private RobodogDialogContainer _container;
        private GameObject _robodogInstance;
        private InventoryButtonsHandler _buttonsHandler;
        private RobodogDragBoxesController _dragBoxesController;
        private LimitedResource _energyResource;
        private string _infoDialogView;
        private string _infoContentView;

        // PORTED_RVA: 0x4e9ac54
        public override string DialogId => "robodog_dialog";

        // PORTED_RVA: 0x4e9ac94
        protected override void OnInit()
        {
            _infoDialogView = GetDialogParam<string>("info_dialog_view");
            _infoContentView = GetDialogParam<string>("info_content_view");
        }

        // PORTED_RVA: 0x4e9ad48
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x4e9ad60
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<RobodogDialogContainer>(DialogId);
            _container.Root.SetActive(true);
            InventoryUiController.ShowWithBackpack();
            InventoryUiController.Container.BottomButtonsLayout.State = 1;

            CharacterModel robodogCharacter = Manager.Player.RobodogModel.CharacterModel;
            _container.Inventory.Init(Manager, robodogCharacter.Inventories, Manager.InventoryViewModel, 25);
            _container.ModulesInventory.Init(Manager, robodogCharacter.Equip, Manager.InventoryViewModel, 25);

            InventoryButtonsHandlerLootInventoriesParams lootParams = new InventoryButtonsHandlerLootInventoriesParams(
                robodogCharacter.Inventories,
                true,
                true,
                true,
                true);
            _buttonsHandler = new InventoryButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController,
                lootParams,
                true,
                string.Empty);

            BattleController battleController = (BattleController)DialogsController.SceneController;
            Battle.Character.CharacterController playerController = battleController.Characters[Manager.Player.Character];
            battleController.Characters.TryGetValue(robodogCharacter, out Battle.Character.CharacterController robodogController);

            _dragBoxesController = new RobodogDragBoxesController(
                Manager,
                robodogCharacter.DragBox,
                Manager.Player.Character.DragBox,
                _container,
                playerController,
                robodogController,
                CloseDialog);
            _dragBoxesController.Activate();

            DrawDog();
            DrawEnergy();
            SelectTab(RobodogTab.Modules);
            Attach();
            TryToShowInfoDialog();
        }

        // PORTED_RVA: 0x4e9b9ec
        private void ShowInfoDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("content_view", _infoContentView);
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_infoDialogView, param));
        }

        // PORTED_RVA: 0x4e9b944
        private async void TryToShowInfoDialog()
        {
            if (LdoePlayerPrefs.GetInt(InfoFirstOpenPrefKey, 0) == 1)
            {
                return;
            }

            LdoePlayerPrefs.SetInt(InfoFirstOpenPrefKey, 1);
            await Task.Yield();
            ShowInfoDialog();
        }

        // PORTED_RVA: 0x4e9b3f4
        private void DrawDog()
        {
            if (_container.PetRoot == null)
            {
                return;
            }

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab_UiRobodog");
            _robodogInstance = Object.Instantiate(prefab, _container.PetRoot);
            _container.HeroRotationComponent.SetToDefault();
        }

        // PORTED_RVA: 0x4e9b530
        private void DrawEnergy()
        {
            _energyResource = Manager.Player.Resources.Get<LimitedResource>("robodog_energy");
            UpdateEnergy(false);
        }

        // PORTED_RVA: 0x4e9b6f0
        private void Attach()
        {
            _energyResource.AmountChanged += OnEnergyChanged;
            _energyResource.BoostChanged += OnEnergyChanged;
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ModulesButton.onClick.AddListener(OnModulesTabClick);
            _container.DragBoxesButton.onClick.AddListener(OnDragBoxesTabClick);
            _container.InfoButton.onClick.AddListener(ShowInfoDialog);
        }

        // PORTED_RVA: 0x4e9bc2c
        private void Detach()
        {
            if (_energyResource != null)
            {
                _energyResource.AmountChanged -= OnEnergyChanged;
                _energyResource.BoostChanged -= OnEnergyChanged;
            }

            if (_container != null)
            {
                _container.ModulesButton.onClick.RemoveListener(OnModulesTabClick);
                _container.DragBoxesButton.onClick.RemoveListener(OnDragBoxesTabClick);
                _container.InfoButton.onClick.RemoveListener(ShowInfoDialog);
            }

            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x4e9bec4
        private void OnModulesTabClick()
        {
            SelectTab(RobodogTab.Modules);
        }

        // PORTED_RVA: 0x4e9becc
        private void OnDragBoxesTabClick()
        {
            SelectTab(RobodogTab.DragBoxes);
        }

        // PORTED_RVA: 0x4e9b640
        private void SelectTab(RobodogTab tab)
        {
            _container.SetTab(tab);
            bool isModules = tab != RobodogTab.DragBoxes;
            InventoryUiController.Container.TakeAllButton.SetActive(isModules);
            InventoryUiController.Container.MergeButton.SetActive(isModules);
            InventoryUiController.Container.PutAllButton.SetActive(isModules);
        }

        // PORTED_RVA: 0x4e9bef0
        private void OnEnergyChanged(IResource resource, double oldValue, double newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }

            UpdateEnergy(true, oldValue < newValue);
        }

        // PORTED_RVA: 0x4e9bb28
        private void UpdateEnergy(bool isAnimated, bool isGrow = false)
        {
            RobodogModel robodogModel = Manager.Player.RobodogModel;
            _container.SetEnergy(
                (float)_energyResource.GetAmount(),
                _energyResource.Maximum,
                (float)_energyResource.DecreaseAmount,
                isAnimated,
                isGrow);
            _container.SetChargeHint(
                _energyResource.GetAmount(),
                robodogModel.MaxEnergy,
                !robodogModel.IsActive);
        }

        // PORTED_RVA: 0x4e9c200
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            if (_container != null)
            {
                _container.Inventory.Dispose();
                _container.ModulesInventory.Dispose();
            }

            _energyResource = null;
            if (_dragBoxesController != null)
            {
                _dragBoxesController.Deactivate();
                _dragBoxesController = null;
            }

            if (_robodogInstance != null)
            {
                Destroy(_robodogInstance);
                _robodogInstance = null;
            }
        }

        // PORTED_RVA: 0x4e9c344
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Container.BottomButtonsLayout.State = 0;
            InventoryUiController.HideWithBackpack();
            InnerDispose();
        }

        // PORTED_RVA: 0x4e9c3b0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4e9c3b8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4e9c3bc
        public RobodogDialog()
        {
        }
    }
}
