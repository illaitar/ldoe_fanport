// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GasStation.OneRewardDialog
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.GasStation
{
    public class OneRewardDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private OneRewardDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private IResource _resource;
        private IResource _resourceMax;
        private IActionDescription _action;
        private CharacterModel _character;
        private static readonly Color ColorRed = new Color(1f, 0.5f, 0.5f, 1f);
        private OneRewardViewDescription _oneRewardViewDescription;

        // PORTED_RVA: 0x50d01c0
        public override string DialogId => "one_reward";

        // PORTED_RVA: 0x50d0200
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50d0204
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<OneRewardDialogContainer>("one_reward_dialog");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.MainSceneController.SetEnableFog(false);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.MainSceneController, InventoryUiController);

            string contentViewId = GetParam<string>("content_view");
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            _oneRewardViewDescription = new OneRewardViewDescription(contentView.ParamsNode);

            _container.TitleLabel.text = LocalizationManager.GetTranslation(contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.GoToShopLabelGo.SetActive(_oneRewardViewDescription.DirectToInbox);
            _container.PriceTextRootGo.SetActive(!_oneRewardViewDescription.HidePoints);
            _container.NpcMessageLabel.text = LocalizationManager.GetTranslation(contentView.Description);
            _container.NpcIcon.sprite = Manager.LoadManager.GetSprite(_oneRewardViewDescription.NpcIcon);
            _container.RewardIcon.sprite = Manager.LoadManager.GetSprite(_oneRewardViewDescription.RewardIcon);
            _container.RewardIcon.SetNativeSize();
            _container.RewardNameLabel.text = LocalizationManager.GetTranslation(_oneRewardViewDescription.RewardName);
            _container.PriceCaptionLabel.text = LocalizationManager.GetTranslation(_oneRewardViewDescription.PriceCaption);
            _container.RewardButtonLabel.text = LocalizationManager.GetTranslation(_oneRewardViewDescription.RewardButtonLabel);

            _resource = Manager.Player.Resources[_oneRewardViewDescription.ResourceId];
            _resourceMax = Manager.Player.Resources[_oneRewardViewDescription.ResourceMaxId];
            _action = Manager.References.Actions[_oneRewardViewDescription.ActionId];
            _container.RewardButton.onClick.AddListener(GetRewardClick);
            _character = Player.Character;
            _character.Inventories.InventoryChanged += OnInventoryChanged;
            UpdateView();
        }

        // PORTED_RVA: 0x50d1054
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50d1058
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.MainSceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            if (_container != null)
            {
                _container.RewardButton.onClick.RemoveListener(GetRewardClick);
                _container = null;
            }
        }

        // PORTED_RVA: 0x50d147c
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50d0dcc
        private void UpdateView()
        {
            _container.RewardButton.interactable = _action.Check(Player);
            int count = (int)(_resource.GetAmount() / _resourceMax.GetAmount());
            _container.PriceAmountLabel.text = count.ToString();
            _container.PriceAmountLabel.color = count >= 1 ? Color.white : ColorRed;
        }

        // PORTED_RVA: 0x50d1494
        private void GetRewardClick()
        {
            if (!_action.Check(Player))
            {
                return;
            }

            _action.Run(Player);
            UpdateView();
            if (_oneRewardViewDescription.DirectToInbox)
            {
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
                {
                    { "category", "inbox" }
                });
            }
        }

        // PORTED_RVA: 0x50d12d0
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_character != null)
            {
                _character.Inventories.InventoryChanged -= OnInventoryChanged;
            }

            _character = null;
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x50d16c0
        protected override void OnNativeReturn()
        {
            base.OnNativeReturn();
        }

        // PORTED_RVA: 0x50d16c8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50d16cc
        public OneRewardDialog()
        {
        }
    }
}
