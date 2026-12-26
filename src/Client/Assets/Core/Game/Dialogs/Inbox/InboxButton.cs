// PORTED_CLASS: Assets.Core.Game.Dialogs.Inbox.InboxButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Utils;
using Assets.Core.Game.Shop.Controllers.InboxItems;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;
using LdoeClient.Models.CumulativePack;
using LdoeClient.Models.FreeInventoryItems;
using LdoeClient.Models.Gacha;
using LdoeClient.Models.Inbox;
using LdoeClient.Models.RewardsBoxes;
using Models.Model.CumulativePackItem;
using Models.Model.CumulativePacks;
using Models.Model.InboxItems;

namespace Assets.Core.Game.Dialogs.Inbox
{
    public class InboxButton : UiPushButtonController
    {
        private const string InboxDialogId = "inbox_dialog";
        private InboxButtonContainer _container;
        private IShopInbox _inbox;
        private IInboxModel _syncInbox;
        private IGachasModel _syncGachas;
        private ICumulativePackModel _syncCumulativePack;
        private IFreeInventoryItemsModel _syncFreeInventoryItems;
        private IRewardsBoxesModel _syncRewardsBoxesModel;

        // PORTED_RVA: 0x4ff24f4
        public override string KeyId => "inbox_button";

        // PORTED_RVA: 0x4ff2534
        protected override void OnInit()
        {
            _container = (InboxButtonContainer)Container;
            _inbox = Manager.Player.ShopInbox;
            _syncInbox = Manager.SyncGameManager.Models.UserModel.Inbox;
            _syncGachas = Manager.SyncGameManager.Models.UserModel.GachasModel;
            _syncCumulativePack = Manager.SyncGameManager.Models.UserModel.CumulativePackModel;
            _syncFreeInventoryItems = Manager.SyncGameManager.Models.FreeInventoryItems;
            _syncRewardsBoxesModel = Manager.SyncGameManager.Models.UserModel.RewardsBoxesModel;
            UpdateNotifications();
            Attach();
            SceneController = null;
        }

        // PORTED_RVA: 0x4ff2aac
        private void UpdateNotifications()
        {
            int count = IsSync() ? GetSyncInboxItemsCount() : GetInboxItemsCount();
            _container.NotifyText.text = count.ToString();
            _container.NotifyGo.SetSafeActive(count > 0);
        }

        // PORTED_RVA: 0x4ff2b38
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            _inbox.ItemAdded += OnItemAdded;
            _inbox.ItemRemoved += OnItemRemoved;
            _inbox.ItemChanged += OnCollectionChanged;
            _syncInbox.OnItemAdded += OnSyncItemAdded;
            _syncInbox.OnItemRemoved += OnSyncItemRemoved;
            _syncInbox.OnInboxRebuilt += OnSyncInboxRebuilt;
            _syncGachas.Added += OnSyncGachaChanged;
            _syncGachas.Removed += OnSyncGachaChanged;
            _syncCumulativePack.BoughtPacks.ItemAdded += OnSyncPackChanged;
            _syncCumulativePack.BoughtPacks.ItemRemoved += OnSyncPackChanged;
            _syncFreeInventoryItems.Added += OnSyncFreeInventoryItemChanged;
            _syncFreeInventoryItems.Removed += OnSyncFreeInventoryItemChanged;
            _syncRewardsBoxesModel.Added += OnSyncRewardsBoxAdd;
            _syncRewardsBoxesModel.Removed += OnSyncRewardsBoxRemove;
            Manager.ModelView.DialogsModel.DialogHide += DialogsModelOnDialogHide;
        }

        // PORTED_RVA: 0x4ff3658
        protected override void OnDispose()
        {
            Detach();
            SceneController = null;
        }

        // PORTED_RVA: 0x4ff3678
        public void DetachLongLivedSubscriptions()
        {
            Detach();
            SceneController = null;
        }

        // PORTED_RVA: 0x4ff3698
        private void Detach()
        {
            _container.Button.onClick.RemoveListener(OnClick);
            _inbox.ItemAdded -= OnItemAdded;
            _inbox.ItemRemoved -= OnItemRemoved;
            _inbox.ItemChanged -= OnCollectionChanged;
            _syncInbox.OnItemAdded -= OnSyncItemAdded;
            _syncInbox.OnItemRemoved -= OnSyncItemRemoved;
            _syncInbox.OnInboxRebuilt -= OnSyncInboxRebuilt;
            _syncGachas.Added -= OnSyncGachaChanged;
            _syncGachas.Removed -= OnSyncGachaChanged;
            _syncCumulativePack.BoughtPacks.ItemAdded -= OnSyncPackChanged;
            _syncCumulativePack.BoughtPacks.ItemRemoved -= OnSyncPackChanged;
            _syncFreeInventoryItems.Added -= OnSyncFreeInventoryItemChanged;
            _syncFreeInventoryItems.Removed -= OnSyncFreeInventoryItemChanged;
            _syncRewardsBoxesModel.Added -= OnSyncRewardsBoxAdd;
            _syncRewardsBoxesModel.Removed -= OnSyncRewardsBoxRemove;
            Manager.ModelView.DialogsModel.DialogHide -= DialogsModelOnDialogHide;
        }

        // PORTED_RVA: 0x4ff4254
        private void OnDestroy()
        {
            Detach();
            SceneController = null;
        }

        // PORTED_RVA: 0x4ff4274
        private void OnSyncRewardsBoxRemove(IRewardsBoxModel model)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4278
        private void OnSyncRewardsBoxAdd(IRewardsBoxModel model)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff427c
        private void OnSyncFreeInventoryItemChanged(IFreeInventoryItemModel item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4280
        private void OnSyncPackChanged(ICumulativePacks model, ICumulativePackItem item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4284
        private void OnSyncGachaChanged(string id)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4288
        private bool IsSync()
        {
            return Manager.Player.Character.States["is_sync"].Activated;
        }

        // PORTED_RVA: 0x4ff43dc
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

        // PORTED_RVA: 0x4ff4600
        private int GetSyncInboxItemsCount()
        {
            int inboxCount = _syncInbox.Items.Count(item => SyncInboxItemUtility.IsItemNew(item.Amount, item.Id));
            int gachasCount = _syncGachas.Count(item => SyncInboxItemUtility.IsItemNew(item.Amount, item.Description.Id));
            int freeItemsCount = _syncFreeInventoryItems.Count(item => SyncInboxItemUtility.IsItemNew((int)item.Amount, item.Description.Id));
            int boxesCount = _syncRewardsBoxesModel.Count(item => SyncInboxItemUtility.IsItemNew(item.Amount, item.Description.Id));
            int invisibleCount = GetInvisibleItemsCount();
            return inboxCount + gachasCount + freeItemsCount + boxesCount - invisibleCount;
        }

        // PORTED_RVA: 0x4ff49fc
        private int GetInvisibleItemsCount()
        {
            InboxFilterCategoryDescription allItemsDesc = Manager.References.ShopInboxItemsDescription.FilteringCategories["all"];
            int gachasCount = _syncGachas.Count(i => allItemsDesc.InvisibleItemsIds.Contains(i.Description.Id));
            int freeItemsCount = _syncFreeInventoryItems.Count(i => allItemsDesc.InvisibleItemsIds.Contains(i.Description.Id));
            int boxesCount = _syncRewardsBoxesModel.Count(i => allItemsDesc.InvisibleItemsIds.Contains(i.Description.Id));
            int packsCount = _syncCumulativePack.BoughtPacks.Keys.Count(i => allItemsDesc.InvisibleItemsIds.Contains(i));
            return gachasCount + freeItemsCount + boxesCount + packsCount;
        }

        // PORTED_RVA: 0x4ff4e00
        private void OnItemAdded(IShopInbox inbox, IShopInboxItem item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e04
        private void OnItemRemoved(IShopInbox inbox, IShopInboxItem item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e08
        private void OnCollectionChanged(IShopInbox inbox)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e0c
        private void OnSyncItemAdded(IInboxItem item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e10
        private void OnSyncItemRemoved(IInboxItem item)
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e14
        private void OnSyncInboxRebuilt()
        {
            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff4e18
        private void OnClick()
        {
            UpdateNotifications();
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            bool reqResult = false;
            ABTestUtility.CheckABTest(Manager, "inbox_button_ab_test", () => reqResult = false, () => reqResult = true);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(InboxDialogId), reqResult);
            Manager.AnalyticsManager.CustomTrack(true, true, "market_2", "inbox", string.Empty, 1, string.Empty);
        }

        // PORTED_RVA: 0x4ff5088
        private void DialogsModelOnDialogHide(string dialogId)
        {
            if (dialogId != InboxDialogId || !IsSync())
            {
                return;
            }

            foreach (IInboxItem item in _syncInbox.Items)
            {
                SyncInboxItemUtility.UpdateItemCount(item.Amount, item.Id);
            }

            foreach (IGachaModel gacha in _syncGachas)
            {
                SyncInboxItemUtility.UpdateItemCount(gacha.Amount, gacha.Description.Id);
            }

            foreach (IFreeInventoryItemModel item in _syncFreeInventoryItems)
            {
                SyncInboxItemUtility.UpdateItemCount((int)item.Amount, item.Description.Id);
            }

            foreach (IRewardsBoxModel box in _syncRewardsBoxesModel)
            {
                SyncInboxItemUtility.UpdateItemCount(box.Amount, box.Description.Id);
            }

            UpdateNotifications();
        }

        // PORTED_RVA: 0x4ff5d64
        public InboxButton()
        {
        }
    }
}
