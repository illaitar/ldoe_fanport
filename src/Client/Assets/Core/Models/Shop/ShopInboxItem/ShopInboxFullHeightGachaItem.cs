// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxFullHeightGachaItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using LdoeClient.Models.Gacha;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxFullHeightGachaItem : ShopInboxGachaItem
    {
        // PORTED_RVA: 0x5bce6e8
        public ShopInboxFullHeightGachaItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bce6ec
        public override bool Check(IEntity player)
        {
            if (!base.Check(player))
            {
                return false;
            }
            return CheckIfSync(player);
        }

        // PORTED_RVA: 0x5bce728
        private bool CheckIfSync(IEntity player)
        {
            if (!player.Context.SyncModels.UserModel.GachasModel.TryGetGacha(_description.StackId, out IGachaModel gacha))
            {
                return true;
            }
            return gacha.Amount > 0;
        }

        // PORTED_RVA: 0x5bce9e4
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }

        // PORTED_RVA: 0x5bceae8
        public float GetExpiringTs(GameManager gameManager)
        {
            if (!gameManager.SyncGameManager.Models.UserModel.GachasModel.TryGetGacha(_description.StackId, out IGachaModel gacha))
            {
                return _description.GetExpiredTs(gameManager.Player, _startTs.GetValue());
            }
            return gacha.ExpiringTs * 0.001f;
        }

        // PORTED_RVA: 0x5bcede0
        public bool CheckIsExpirable(IEntity player)
        {
            if (player.Context.SyncModels.UserModel.GachasModel.TryGetGacha(_description.StackId, out _))
            {
                return true;
            }
            return IsExpirable(player);
        }
    }
}
