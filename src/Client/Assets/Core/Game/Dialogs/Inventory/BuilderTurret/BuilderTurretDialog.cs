// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private BuilderTurretContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private CollectionView _collectionView;
        private long _lastTs;
        private TurretBuilding _turret;
        private ICollectionCompleteFx _collectionCompleteFx;
        private CharacterModel _turetCharacter;
        private InventoryViewModel _inventoryViewModel;
        private BuilderTurretViewDescription _view;

        // PORTED_RVA: 0x5153c08
        public override string DialogId { get; }

        // PORTED_RVA: 0x515576c
        public BuilderTurretDialog()
        {
            DialogId = "builder_turret";
        }

        // PORTED_RVA: 0x5153c10
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x5153c2c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5153c44
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<BuilderTurretContainer>("builder_turret");
            BattleController battleController = (BattleController)DialogsController.SceneController;
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.UpgradeButton.onClick.AddListener(OnUpgradeClick);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            _container.PanelGo.SetActive(true);

            _collectionCompleteFx = GetParam<ICollectionCompleteFx>("complete_fx");
            _turret = GetParam<TurretBuilding>("builder_turret");
            _turetCharacter = battleController.Location.Get<Characters>("characters").GetItem(_turret.AvatarIndex);

            ContentView contentView = Manager.References.ContentViews[_turret.Description.Id];
            _view = new BuilderTurretViewDescription(contentView.ParamsNode);
            _collectionView = Manager.References.CollectionViews[_turret.Collection.Description.Id];

            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(_collectionView.Name, true, 0, true, false, null, null, true);
            _container.TurretImage.sprite = Manager.LoadManager.GetSprite(_collectionView.Sprite);
            _container.TurretImageTransform.localScale = _collectionView.SpriteSize * Vector3.one;
            _container.TurretImage.SetNativeSize();

            _container.FuelCell.Init(Manager, _inventoryViewModel, _turetCharacter, _view.FuelCell);
            _container.RepareCell.Init(Manager, _inventoryViewModel, _turetCharacter, _view.RepareCell);
            _container.TurretStatsController.Init(Manager, _turetCharacter, _view);

            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _container.UpgradeButton.interactable = !_turret.Collection.IsBuilt;
            _container.UpgradeButton.gameObject.SetSafeActive(!_turret.Collection.IsCompleted);
        }

        // PORTED_RVA: 0x5154f2c
        protected override void OnHide()
        {
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            _container.PanelGo.SetActive(false);
            _container = null;
        }

        // PORTED_RVA: 0x51551d8
        private void Update()
        {
            if (!IsShow)
            {
                return;
            }

            long now = (long)Manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }

            _lastTs = now;
            _container.FuelCell.UpdateButton();
            _container.RepareCell.UpdateButton();
            _container.TurretStatsController.UpdateFuel();
        }

        // PORTED_RVA: 0x5155548
        private void OnUpgradeClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("collection", _turret.Collection);
            param.Add("complete_fx", _collectionCompleteFx);
            param.Add("builder_turret", _turret);
            param.Add("building", _turret);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("builder_turret_collection", param));
        }

        // PORTED_RVA: 0x5155758
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5155760
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5155000
        private void InnerDispose()
        {
            StopAllCoroutines();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            if (_container == null)
            {
                return;
            }

            _container.UpgradeButton.onClick.RemoveListener(OnUpgradeClick);
            _container.FuelCell.Dispose();
            _container.RepareCell.Dispose();
            _container.TurretStatsController.Dispose();
        }

        // PORTED_RVA: 0x5155768
        protected override void OnDispose()
        {
            InnerDispose();
        }
    }
}
