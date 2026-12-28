// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxGuaranteedRewardsGachaItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxGuaranteedRewardsGachaItemLogic : InboxItemLogic<ShopInboxGuaranteedRewardsGachaItem>
    {
        // PORTED_RVA: 0x49644a8
        public InboxGuaranteedRewardsGachaItemLogic(GameManager manager, ShopInboxGuaranteedRewardsGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x4964518
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ShopDotaGachaViewDescription gachaViewDescription = _gameManager.References.ShopDotaGachasViewDescriptions[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(gachaViewDescription.InboxSprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(gachaViewDescription.Name);
        }

        // PORTED_RVA: 0x4964678
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4964700
        protected override void OnOpenDialog()
        {
            ShopDotaGachaControllerProvider dataProvider = new ShopDotaGachaControllerProvider(_gameManager, _inboxItem.Description.StackId);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("gacha_id", _inboxItem.Description.StackId);
            dialogParams.Add("category", "inbox");
            dialogParams.Add("data_provider", dataProvider);
            dialogParams.Add("stay_on_prev_scroll_pos", true);
            _gameManager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop_guaranteed_rewards_gacha", dialogParams);
        }

        // PORTED_RVA: 0x4964908
        public override void UpdateStatus()
        {
            if (_inboxItem.IsExpirable(_gameManager.Player))
            {
                double timeLeft = Math.Max(_inboxItem.GetExpiringTs(_gameManager.Player) - _gameManager.TsNow.Now, 0d);
                _itemContainer.TimeLabel.text = TextHelper.ParsTime(timeLeft);
            }
        }
    }
}
