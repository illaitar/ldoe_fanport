// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxSyncResourceItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Manager.ServerCommands.Commands;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Shop.View;
using I2.Loc;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxSyncResourceItemLogic : InboxItemLogic<ShopInboxSyncStackItem>
    {
        private readonly IServerCommandModel _commandModel;

        // PORTED_RVA: 0x4966754
        public InboxSyncResourceItemLogic(GameManager gameManager, ShopInboxSyncStackItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
            _commandModel = gameManager.Player.ServerCommandModel;
            Attach();
        }

        // PORTED_RVA: 0x4966998
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ServerResourceViewDescription resourceView = _gameManager.References.ServerResourceViewDescriptions[inboxItemDescription.StackId];
            ShopInboxItemViewDescription inboxItemView = _gameManager.References.ShopInboxItemsViewDescriptions[_inboxItem.Description.Id];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(resourceView.Icon);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.Term = resourceView.Name;
            _itemContainer.ButtonLocalize.Term = "ui_inventory_use_button";
            _itemContainer.Button.gameObject.SetActive(!inboxItemView.IsHideButton);
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4966c84
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4966d0c
        protected override void OnOpenDialog()
        {
            if (_inboxItem.CheckToTake(_gameManager.Player) && _commandModel.IsEmpty)
            {
                IClientCommand command = _gameManager.Player.BoolFlags["is_sync"].IsActive
                    ? (IClientCommand)new UseSyncEnergyDrinkCommand(_gameManager.Player)
                    : new UseEnergyDrinkCommand(_gameManager.Player);
                _commandModel.AddAction(command);
                return;
            }
            _itemContainer.LabelNotifyController.Show(LocalizationManager.GetTermTranslation("shop_full_energy_message"));
        }

        // PORTED_RVA: 0x49670a0
        protected override bool Check()
        {
            return true;
        }

        // PORTED_RVA: 0x4966bc0
        private void UpdateButtonState()
        {
            _itemContainer.Button.interactable = _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x49667f4
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x49670a8
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x4967250
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4967254
        private void OnActionClear()
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x4967258
        public override void UpdateStatus()
        {
            UpdateButtonState();
        }

        // PORTED_RVA: 0x496725c
        public override void Dispose()
        {
            Detach();
        }
    }
}
