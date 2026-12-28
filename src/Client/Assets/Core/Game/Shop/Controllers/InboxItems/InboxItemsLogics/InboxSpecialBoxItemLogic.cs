// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxSpecialBoxItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopGacha;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxSpecialBoxItemLogic : InboxItemLogic<ShopInboxGachaItem>
    {
        // PORTED_RVA: 0x4964208
        public InboxSpecialBoxItemLogic(GameManager manager, ShopInboxGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x4965974
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ShopGachaViewDescription gachaViewDescription = _gameManager.References.ShopGachasViewDescriptions[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(gachaViewDescription.InboxSprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(gachaViewDescription.Name);
        }

        // PORTED_RVA: 0x4965ad4
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4965b5c
        protected override void OnOpenDialog()
        {
            ShopGachaViewDescription gachaViewDescription = _gameManager.References.ShopGachasViewDescriptions[_inboxItem.Description.StackId];
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(gachaViewDescription.ViewReward.Type, _gameManager, gachaViewDescription.ViewReward);
            SpecialBoxDialog dialog = GetSpecialBoxDialog();
            dialog.AddOnConfirm(OnOkClick);
            dialog.Setup(rewardInfo.GetInfo().ToList(), gachaViewDescription.Name, gachaViewDescription.BigSprite);
            dialog.Show();
        }

        // PORTED_RVA: 0x4965e38
        protected virtual SpecialBoxDialog GetSpecialBoxDialog()
        {
            return _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("special_box");
        }

        // PORTED_RVA: 0x4965eb8
        private void OnOkClick(bool result)
        {
            if (!result)
            {
                return;
            }
            ShopGachaDescription gachaDescription = _gameManager.References.ShopGachasDescriptions[_inboxItem.Description.StackId];
            gachaDescription.MainReward.Award(_gameManager.Player);
            _inboxItem.Take(_gameManager.Player);
        }
    }
}
