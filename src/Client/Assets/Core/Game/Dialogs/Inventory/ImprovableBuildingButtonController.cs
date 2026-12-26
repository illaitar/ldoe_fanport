// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ImprovableBuildingButtonController
namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ImprovableBuildingButtonController : global::Assets.Core.Game.Dialogs.Inventory.IBuildingButtonController
    {
        private readonly global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer _gradeUpButton;
        private readonly global::Assets.Core.Models.Builder.Building.ImprovableContainerFurnitureBuilding _chest;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        private readonly global::Assets.Core.Game.Battle.Gui.InventoryUI.ButtonContainer _paintButton;
        private global::Assets.Core.Models.Content.ContentView _contentView;

        // PORTED_RVA: 0x50468c0
        public ImprovableBuildingButtonController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Models.Builder.Building.ImprovableContainerFurnitureBuilding gradableContainerFurnitureBuilding)
        {
            _manager = manager;
            _inventoryUiController = inventoryUiController;
            _gradeUpButton = _inventoryUiController.Container.ChestGradeUpButton;
            _paintButton = _inventoryUiController.Container.ChestPaintButton;
            _chest = gradableContainerFurnitureBuilding;
            _contentView = _manager.References.ContentViews[_chest.FurnitureDescription.Id];
        }

        // PORTED_RVA: 0x5046a68
        public void Activate()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_gradeUpButton.Root, GetCanLevelUp());
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_paintButton.Root, GetCanPaint());
            if (_chest != null)
            {
                _gradeUpButton.Button.onClick.AddListener(OnChestGradeUpClick);
                _chest.OnLevelUp += OnLevelChanged;
            }
            UpdateChestTitle();
        }

        // PORTED_RVA: 0x5046d2c
        private void UpdateChestTitle()
        {
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[_chest.FurnitureDescription.Id];
            global::Assets.Core.Models.Builder.Building.Views.StructureView structureView = _manager.References.FurnitureViews[_chest.FurnitureDescription.Id];
            int level = _chest.Level;
            string levelFormat = " " + global::I2.Loc.LocalizationManager.GetTranslation(global::Extensions.RawNodeExtension.GetString(_contentView.ParamsNode, "chest_level_term", string.Empty));
            string levelSuffix = string.Format(levelFormat, level + 1);
            _inventoryUiController.Container.LootTitleLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(stackView.Name) + levelSuffix;
            _inventoryUiController.Container.LootTitleIcon.sprite = _manager.LoadManager.GetSprite(structureView.LootTitleSprite);
            _inventoryUiController.Container.LootTitleIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x5046bd0
        private bool GetCanLevelUp()
        {
            return _chest != null && !_chest.IsMaxLevel;
        }

        // PORTED_RVA: 0x50470e8
        private void OnLevelChanged()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_gradeUpButton.Root, GetCanLevelUp());
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_paintButton.Root, GetCanPaint());
            UpdateChestTitle();
        }

        // PORTED_RVA: 0x5046bfc
        private bool GetCanPaint()
        {
            if (!_manager.References.FurnitureViews[_chest.FurnitureDescription.Id].CanPaint)
            {
                return false;
            }
            return CheckIsHome(_manager.Player);
        }

        // PORTED_RVA: 0x5047164
        private bool CheckIsHome(global::Assets.Core.Models.Users.Player player)
        {
            return player.GlobalMapMovement.IsHomeLocation;
        }

        // PORTED_RVA: 0x5047194
        private void OnChestGradeUpClick()
        {
            bool canLevelUp = _chest.CheckLevelUp(_chest, _manager.LocationsManager.Current.BuilderModel, _manager.EntityContext.Arguments);
            bool canLevelUpWithoutPrice = _chest.CheckLevelUp(_chest, _manager.LocationsManager.Current.BuilderModel, _manager.EntityContext.Arguments, false);
            bool canBuyShopPack = canLevelUpWithoutPrice && global::Client.Helpers.OfferHelper.ThereIsAvailableShopPack(_manager, _chest.LevelUpShopPack);
            global::Assets.Core.Game.Dialogs.ActionStacksPayDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.ActionStacksPayDialogController>("action_stacks_pay");
            bool requirementCheck = canLevelUp || canBuyShopPack;
            bool ignorePrice = canBuyShopPack && !canLevelUp;
            global::Client.Game.Dialogs.UpgradeNotifyDescription notifyDescription = CreateUpgradeNotifyDescription(requirementCheck ? global::Assets.Core.Models.Builder.ECheckBuilding.OK : global::Assets.Core.Models.Builder.ECheckBuilding.ERROR, ignorePrice ? "ui_buy_button" : string.Empty);
            dialog.Setup(_manager.Player.Character, _chest.LevelUpPrice, notifyDescription, requirementCheck, ignorePrice);
            dialog.SetCaption(GetCaption(notifyDescription));
            dialog.AddOnConfirm(OnConfirmUpgradeClick);
            dialog.Show();
        }

        // PORTED_RVA: 0x50474c4
        private string GetCaption(global::Client.Game.Dialogs.UpgradeNotifyDescription upgradeNotifyDescription)
        {
            string term = upgradeNotifyDescription == null || string.IsNullOrEmpty(upgradeNotifyDescription.CaptionTerm)
                ? global::Extensions.RawNodeExtension.GetString(_contentView.ParamsNode, "upgrade_term", string.Empty)
                : upgradeNotifyDescription.CaptionTerm;
            return global::I2.Loc.LocalizationManager.GetTranslation(term);
        }

        // PORTED_RVA: 0x5047438
        private global::Client.Game.Dialogs.UpgradeNotifyDescription CreateUpgradeNotifyDescription(global::Assets.Core.Models.Builder.ECheckBuilding checkResult, string overrideButtonLabel)
        {
            return new global::Client.Game.Dialogs.UpgradeNotifyDescription(_contentView, checkResult, overrideButtonLabel, ResolveUpgradeParametersNode());
        }

        // PORTED_RVA: 0x50475b8
        private global::System.Collections.Generic.IDictionary<string, object> ResolveUpgradeParametersNode()
        {
            string levelUpParamsId = _chest.LevelUpParamsId;
            if (!string.IsNullOrEmpty(levelUpParamsId) && _manager.References.ContentViews.TryGetValue(levelUpParamsId, out global::Assets.Core.Models.Content.ContentView view))
            {
                return view.ParamsNode;
            }
            return _contentView.ParamsNode;
        }

        // PORTED_RVA: 0x5047664
        private void OnConfirmUpgradeClick(bool result)
        {
            if (!result)
            {
                return;
            }
            if (_chest.CheckLevelUp(_chest, _manager.LocationsManager.Current.BuilderModel, _manager.EntityContext.Arguments))
            {
                LevelUp();
            }
            else if (_chest.CheckLevelUp(_chest, _manager.LocationsManager.Current.BuilderModel, _manager.EntityContext.Arguments, false) && global::Client.Helpers.OfferHelper.ThereIsAvailableShopPack(_manager, _chest.LevelUpShopPack))
            {
                ShowLevelUpShopPack();
            }
        }

        // PORTED_RVA: 0x504777c
        private void LevelUp()
        {
            _chest.LevelUp(_chest, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x50477c8
        private void ShowLevelUpShopPack()
        {
            global::Assets.Core.Game.Shop.ShopDialogController shopDialog = _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<global::Assets.Core.Game.Shop.ShopDialogController>("shop");
            shopDialog.OpenShopPackDialog(_chest.LevelUpShopPack, buildingId: _chest.Guid);
        }

        // PORTED_RVA: 0x50478ac
        public void Deactivate()
        {
            if (_chest == null)
            {
                return;
            }
            _gradeUpButton.Button.onClick.RemoveListener(OnChestGradeUpClick);
            _chest.OnLevelUp -= OnLevelChanged;
        }
    }
}
