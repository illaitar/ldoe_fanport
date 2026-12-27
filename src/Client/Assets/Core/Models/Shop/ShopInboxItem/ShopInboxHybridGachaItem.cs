// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxHybridGachaItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using LdoeClient.Models.Gacha;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxHybridGachaItem : ShopInboxGachaItem
    {
        // PORTED_RVA: 0x5bcf204
        public bool IsExpired => true;

        // PORTED_RVA: 0x5bcf20c
        public ShopInboxHybridGachaItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bcf210
        public override bool Check(IEntity player)
        {
            IGachaModel gachaModel = player.Context.SyncModels.UserModel.GachasModel[_description.StackId];
            return base.Check(player) && gachaModel.Amount > 0;
        }

        // PORTED_RVA: 0x5bcf4d0
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }

        // PORTED_RVA: 0x5bcf5d4
        public float GetExpiringTs(GameManager gameManager)
        {
            IGachaModel gachaModel = gameManager.SyncGameManager.Models.UserModel.GachasModel[_description.StackId];
            return gachaModel.ExpiringTs * 0.001f;
        }
    }
}
