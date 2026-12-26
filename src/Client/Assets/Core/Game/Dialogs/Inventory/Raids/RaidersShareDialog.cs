// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Raids.RaidersShareDialog
namespace Assets.Core.Game.Dialogs.Inventory.Raids
{
    public class RaidersShareDialog : global::Assets.Core.Game.Dialogs.DialogController, global::UnityEngine.EventSystems.ISubmitHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.ICancelHandler
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private global::Assets.Core.Game.Dialogs.Inventory.Containers.RaidersShareContainer _container;
        private global::Assets.Core.Game.Dialogs.Raids.RaidersShareViewDescription _view;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement0;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement1;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement2;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement3;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement4;
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private global::Assets.Core.Models.Resources.LimitedResource _reputationResource;
        private global::Assets.Core.Models.Actions.IActionDescription _reputationAction;
        private const string ReputationStr = "{0}/{1}";

        // PORTED_RVA: 0x50acb44
        public override string DialogId => "raiders_share";

        // PORTED_RVA: 0x50acb84
        protected override void OnInit()
        {
            _view = new global::Assets.Core.Game.Dialogs.Raids.RaidersShareViewDescription(DialogDescription.Params);
            _requirement0 = Manager.References.Requirements[_view.Requirement0].Requirement;
            _requirement1 = Manager.References.Requirements[_view.Requirement1].Requirement;
            _requirement2 = Manager.References.Requirements[_view.Requirement2].Requirement;
            _requirement3 = Manager.References.Requirements[_view.Requirement3].Requirement;
            _requirement4 = Manager.References.Requirements[_view.Requirement4].Requirement;
            _reputationResource = Player.Resources.Get<global::Assets.Core.Models.Resources.LimitedResource>(_view.ResourceId);
            _reputationAction = Manager.References.Actions[_view.ActionId];
        }

        // PORTED_RVA: 0x50ad06c
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50ad084
        private void OnShareClick()
        {
            if (_reputationAction.Check(Player, _arguments))
            {
                double before = _reputationResource.GetAmount();
                foreach (var cell in _inventories.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        Manager.AnalyticsManager.CustomTrack(true, true, "raider_base_summon", "chest_give", cell.Stack.Id, cell.Stack.GetAmount(), string.Empty, null);
                    }
                }
                _reputationAction.Make(Player, _arguments);
                double after = _reputationResource.GetAmount();
                Manager.AnalyticsManager.CustomTrack(true, true, "raider_base_summon", "reputation_get", string.Empty, (int)(after - before), string.Empty, null);
            }
            CloseDialog();
        }

        // PORTED_RVA: 0x50ad870
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.Containers.RaidersShareContainer>("raiders_share");
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ShareButton.onClick.AddListener(OnShareClick);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            _inventories = GetParam<global::Assets.Core.Models.InventoryModels.IInventories>("inventories", null);
            _container.InventorySlots.Init(Manager, _inventories, InventoryUiController.InventoryViewModel, 25);
            var lootParams = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams(_inventories, false, false, false, true);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController, lootParams, true, "");
            _inventories.InventoryChanged += OnInventoryChanged;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("character", GetParam<global::Assets.Core.Models.Entity.IEntity>("character", null));
            _arguments.AddEntity("location", GetParam<global::Assets.Core.Models.Entity.IEntity>("location", null));
            _container.ReputationAmountLabel.text = string.Format("{0}/{1}", _reputationResource.GetAmount(), _reputationResource.Maximum);
            _container.BarImage.fillAmount = (float)(_reputationResource.GetAmount() / (double)_reputationResource.Maximum);
            if (_inventories.IsEmpty())
            {
                _container.RaiderMessageLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(_view.RaiderDefaultMessage);
            }
            else
            {
                UpdateMessage();
            }
            UpdateShareButton();
        }

        // PORTED_RVA: 0x50ae3b4
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateMessage();
            UpdateShareButton();
        }

        // PORTED_RVA: 0x50ae27c
        private void UpdateShareButton()
        {
            string key = _inventories.IsEmpty() ? _view.ShareButtonNothingText : _view.ShareButtonTest;
            _container.ShareButtonLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(key);
        }

        // PORTED_RVA: 0x50adf20
        private void UpdateMessage()
        {
            string key;
            if (_requirement4.Check(Player, _arguments))
            {
                key = _view.RaiderMessage5;
            }
            else if (_requirement3.Check(Player, _arguments))
            {
                key = _view.RaiderMessage4;
            }
            else if (_requirement2.Check(Player, _arguments))
            {
                key = _view.RaiderMessage3;
            }
            else if (_requirement1.Check(Player, _arguments))
            {
                key = _view.RaiderMessage2;
            }
            else if (_requirement0.Check(Player, _arguments))
            {
                key = _view.RaiderMessage1;
            }
            else
            {
                key = _view.RaiderMessage0;
            }
            _container.RaiderMessageLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(key);
        }

        // PORTED_RVA: 0x50ae3cc
        protected override void OnHide()
        {
            StopAllCoroutines();
            if (_inventories != null)
            {
                _inventories.InventoryChanged -= OnInventoryChanged;
            }
            InventoryUiController.Hide();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ShareButton.onClick.RemoveListener(OnShareClick);
            ButtonsHandlerDispose();
            _container.InventorySlots.Dispose();
            InventoryUiController.Container.LootSlotsController.Dispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50ae6b0
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50ae6b8
        public void OnSubmit(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            if (_buttonsHandler == null)
            {
                return;
            }
            if (InventoryUiController.InventoryViewModel.CurrentSelected.Item != null)
            {
                return;
            }
            if (Manager.Context.InputModel.IsSubmitCommited)
            {
                return;
            }
            _buttonsHandler.TakeAll();
            Manager.Context.InputModel.CommitSubmit();
        }

        // PORTED_RVA: 0x50ae76c
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50ae674
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x50ae774
        protected override void OnDispose()
        {
            StopAllCoroutines();
            if (_container != null)
            {
                _container.ShareButton.onClick.RemoveListener(OnShareClick);
                _container.InventorySlots.Dispose();
            }
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_inventories != null)
            {
                _inventories.InventoryChanged -= OnInventoryChanged;
            }
            ButtonsHandlerDispose();
            InventoryUiController.Container.LootSlotsController.Dispose();
        }

        // PORTED_RVA: 0x50ae9c4
        public RaidersShareDialog()
        {
        }
    }
}
