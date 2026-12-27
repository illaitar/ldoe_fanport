// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton.StoreButtonController
using System.Linq;
using Assets.Core.Game.Battle.Utils;
using Assets.Core.Game.Dialogs.Preinitialized;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using LdoeClient.Models.CumulativePack;
using LdoeClient.Models.FreeInventoryItems;
using LdoeClient.Models.Gacha;
using LdoeClient.Models.Inbox;
using LdoeClient.Models.RewardsBoxes;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.StoreButton
{
    public class StoreButtonController : UiPushButtonController
    {
        private IShopInbox _inbox;
        private IInboxModel _syncInbox;
        private IGachasModel _syncGachas;
        private ICumulativePackModel _syncCumulativePack;
        private IFreeInventoryItemsModel _syncFreeInventoryItems;
        private IRewardsBoxesModel _syncRewardsBoxesModel;
        private bool _needCheckInbox;

        // PORTED_RVA: 0x4d108b8
        public override string KeyId => "shop_button";

        // PORTED_RVA: 0x4d108f8
        public override string InputActionId => "General/Store";

        // PORTED_RVA: 0x4d10938
        // PORTED_RVA: 0x4d10940
        public StoreButtonContainer StoreContainer { get; private set; }

        // PORTED_RVA: 0x4d11e18
        protected virtual bool IsShowCountNotify => true;

        // PORTED_RVA: 0x4d10948
        protected override void OnInit()
        {
            StoreContainer = Container as StoreButtonContainer;
            _inbox = Manager.Player.ShopInbox;
            _syncInbox = Manager.SyncGameManager.Models.UserModel.Inbox;
            _syncGachas = Manager.SyncGameManager.Models.UserModel.GachasModel;
            _syncCumulativePack = Manager.SyncGameManager.Models.UserModel.CumulativePackModel;
            _syncFreeInventoryItems = Manager.SyncGameManager.Models.FreeInventoryItems;
            _syncRewardsBoxesModel = Manager.SyncGameManager.Models.UserModel.RewardsBoxesModel;

            Manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogHidden += OnDialogHidden;
            Manager.ModelView.DialogsModel.DialogHide += DialogsModelOnDialogHide;

            ABTestUtility.CheckABTest(Manager, "inbox_button_ab_test", () => _needCheckInbox = false, () => _needCheckInbox = true);

            StoreContainer.NotificationLabel.Prepare();
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d11200
        private void DialogsModelOnDialogHide(string dialogId)
        {
            if (dialogId == "inbox_dialog")
            {
                UpdateNotifications();
            }
        }

        // PORTED_RVA: 0x4d11274
        private void OnSecondRateTick()
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4d11080
        protected void UpdateNotifications()
        {
            ShopViewDescription activeShopView = ShopUtility.GetActiveShopViewDescription(Manager);
            int state = 0;

            if (!IsCoop())
            {
                bool hasInbox = false;
                if (_needCheckInbox)
                {
                    int inboxCount = IsSync() ? GetSyncInboxItemsCount() : GetInboxItemsCount();
                    hasInbox = inboxCount > 0;
                }

                state = hasInbox ? 1 : 0;
                if (EnableStatusListener.UiEnabled)
                {
                    if (activeShopView.StoreHaveFreePackNotification(Manager))
                    {
                        state = 4;
                    }

                    if (activeShopView.StoreHaveAdPackNotification(Manager))
                    {
                        state = 3;
                    }

                    if (!IsSync() && Manager.Player.ShopModel.HasNewPacks())
                    {
                        state = 2;
                    }
                }
            }

            if (StoreContainer.NotificationStateGroup != null)
            {
                StoreContainer.NotificationStateGroup.State = state;
            }
        }

        // PORTED_RVA: 0x4d112a0
        private bool IsSync()
        {
            return Manager.Player.Character.States["is_sync"].Activated;
        }

        // PORTED_RVA: 0x4d11278
        private bool IsCoop()
        {
            return Manager.SyncGameManager.Models.BattleModel.InCoopPartyBattle;
        }

        // PORTED_RVA: 0x4d113f4
        private int GetInboxItemsCount()
        {
            int count = 0;
            foreach (IShopInboxItem item in _inbox.Items)
            {
                if (item.IsNew)
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x4d11618
        private int GetSyncInboxItemsCount()
        {
            int itemsCount = _syncInbox.Items.Count(item =>
                item.Amount > 0 && LdoePlayerPrefs.GetInt(item.Id + "_previous_count", 0) < item.Amount);
            int gachasCount = _syncGachas.Count(item =>
                item.Amount > 0 && LdoePlayerPrefs.GetInt(item.Description.Id + "_previous_count", 0) < item.Amount);
            int freeItemsCount = _syncFreeInventoryItems.Count(item =>
                (int)item.Amount > 0 && LdoePlayerPrefs.GetInt(item.Description.Id + "_previous_count", 0) < (int)item.Amount);
            int rewardsBoxesCount = _syncRewardsBoxesModel.Count(item =>
                item.Amount > 0 && LdoePlayerPrefs.GetInt(item.Description.Id + "_previous_count", 0) < item.Amount);
            return itemsCount + gachasCount + freeItemsCount + rewardsBoxesCount - GetInvisibleItemsCount();
        }

        // PORTED_RVA: 0x4d11a14
        private int GetInvisibleItemsCount()
        {
            InboxFilterCategoryDescription category = Manager.References.ShopInboxItemsDescription.FilteringCategories["all"];
            int gachasCount = _syncGachas.Count(i => category.InvisibleItemsIds.Contains(i.Description.Id));
            int freeItemsCount = _syncFreeInventoryItems.Count(i => category.InvisibleItemsIds.Contains(i.Description.Id));
            int rewardsBoxesCount = _syncRewardsBoxesModel.Count(i => category.InvisibleItemsIds.Contains(i.Description.Id));
            int cumulativePacksCount = _syncCumulativePack.BoughtPacks.Keys.Count(i => category.InvisibleItemsIds.Contains(i));
            return gachasCount + freeItemsCount + rewardsBoxesCount + cumulativePacksCount;
        }

        // PORTED_RVA: 0x4d11e20
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop");
        }

        // PORTED_RVA: 0x4d11ec0
        private void OnDialogHidden(IPreinitializedDialogController dialogController)
        {
            if (dialogController is HorizontalShopDialogController)
            {
                UpdateNotifications();
            }
        }

        // PORTED_RVA: 0x4d11f44
        protected override void OnDispose()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.DialogHidden -= OnDialogHidden;
            Manager.ModelView.DialogsModel.DialogHide -= DialogsModelOnDialogHide;
            StoreContainer.NotificationLabel.Release();
        }

        // PORTED_RVA: 0x4d120d4
        public StoreButtonController()
        {
        }
    }
}
