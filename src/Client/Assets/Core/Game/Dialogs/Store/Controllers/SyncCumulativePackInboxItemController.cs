// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.SyncCumulativePackInboxItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Sync;
using Extensions;
using Framework.Legacy.Core.Value;
using I2.Loc;
using LdoeClient.Callbacks;
using Models.Model.CumulativePackDescription;
using Models.Model.DescriptionCounter;
using Models.Model.InventoryItem;
using Utils;

namespace Assets.Core.Game.Dialogs.Store.Controllers
{
    public class SyncCumulativePackInboxItemController : BaseInboxItemController
    {
        private SyncCumulativePackInboxItemControllerDataProvider _packInboxItemDataProvider;

        // PORTED_RVA: 0x4e24b14
        public override void Init(GameManager manager, IInboxItemControllerDataProvider itemDataProvider)
        {
            base.Init(manager, itemDataProvider);
            _packInboxItemDataProvider = (SyncCumulativePackInboxItemControllerDataProvider)itemDataProvider;
            SyncCumulativePackViewDescription viewDescription = manager.References.SyncCumulativePackViewDescriptions[_packInboxItemDataProvider.Pack.Description.Id];
            Container.Icon.sprite = Manager.LoadManager.GetSprite(viewDescription.Icon);
            if (ShopUtility.GetActiveShopViewDescription(Manager).NativeSizeInboxItems)
            {
                Container.Icon.SetNativeSize();
            }
            Container.NameLocalize.Term = viewDescription.Name;
            Container.AmountLabel.enabled = false;
            Container.TimeLabel.gameObject.SetActive(true);
            UpdateTimeLabel();
        }

        // PORTED_RVA: 0x4e24e00
        private void UpdateTimeLabel()
        {
            Container.TimeLabel.text = TextHelper.ParsTime(_packInboxItemDataProvider.Pack.ExpireTs * 0.001 - Manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4e24fa8
        public override void UpdateLockState()
        {
            if (Container.LockStateGroup != null)
            {
                Container.LockStateGroup.State = Manager.Player.BoolFlags["is_sync"].IsActive ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4e25174
        public override void UpdateStatus()
        {
            UpdateTimeLabel();
        }

        // PORTED_RVA: 0x4e25178
        protected override void TakeItem()
        {
            if (!Manager.Player.BoolFlags["is_sync"].IsActive)
            {
                OverlayDialogDescription dialogDescription = Manager.References.OverlayDialogs["sync_inbox_item"];
                ShowMessageNotifyDialog notifyDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
                string header = LocalizationManager.GetTermTranslation(dialogDescription.Params.GetString("not_accessible_dialog_header", ""), true);
                string body = LocalizationManager.GetTermTranslation(dialogDescription.Params.GetString("not_accessible_dialog_body", ""), true);
                notifyDialog.SetText(header, body);
                notifyDialog.Show();
                return;
            }

            Container.Button.interactable = false;
            Container.ButtonText.enabled = false;
            Container.LoadingGameObject.SetSafeActive(true);
            Manager.SyncGameManager.Senders.UseCumulativePackMessageSender.Send(
                _packInboxItemDataProvider.Pack.Id,
                new SimpleCallbacks(OnComplete, OnFail));
        }

        // PORTED_RVA: 0x4e25658
        private void OnComplete(IValue value)
        {
            Container.Button.interactable = true;
            Container.ButtonText.enabled = true;
            Container.LoadingGameObject.SetSafeActive(false);
            if (Manager.ModelView.DialogsModel.OverlayDialogs == null)
            {
                return;
            }

            List<SingleRewardInfo> rewardInfos = GetRewardInfos();
            SyncCumulativePackViewDescription viewDescription = Manager.References.SyncCumulativePackViewDescriptions[_packInboxItemDataProvider.Pack.Description.Id];
            SpecialBoxDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("simple_box");
            dialog.Setup(rewardInfos, viewDescription.Name, viewDescription.Icon);
            dialog.Show();
        }

        // PORTED_RVA: 0x4e2590c
        private List<SingleRewardInfo> GetRewardInfos()
        {
            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            Framework.Legacy.Core.Collection.IReadOnlyCollection<ICumulativePackLevelDescription> levels = _packInboxItemDataProvider.Pack.Description.Levels;
            for (int i = 0; i <= _packInboxItemDataProvider.Pack.Level; i++)
            {
                ICumulativePackLevelDescription levelDescription = levels[i];
                if (levelDescription.Reward.SyncCoins > 0)
                {
                    ServerResourceViewDescription coinsView = Manager.References.ServerResourceViewDescriptions["sync_coins"];
                    result.Add(new SingleRewardInfo(
                        coinsView.Id,
                        coinsView.Icon,
                        levelDescription.Reward.SyncCoins,
                        coinsView.Name,
                        coinsView.Description,
                        coinsView.Material,
                        true,
                        coinsView.AmountFormatter));
                }
                foreach (IDescriptionCounter<IInventoryItemDescription> counter in levelDescription.Reward.InboxItems)
                {
                    SyncInventoryItemViewDescription itemView = Manager.References.SyncInventoryItemViewDescriptions[counter.Description.Id];
                    result.Add(new SingleRewardInfo(
                        itemView.Id,
                        itemView.Icon,
                        counter.Count,
                        itemView.Name,
                        itemView.Description));
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4e26490
        private void OnFail(IValue value)
        {
            Container.Button.interactable = true;
            Container.ButtonText.enabled = true;
            Container.LoadingGameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4e264f0
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4e264f4
        public SyncCumulativePackInboxItemController()
        {
        }
    }
}
