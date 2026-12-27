// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxAbonementItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopAbonement;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxAbonementItem : ShopInboxGachaItem
    {
        private bool _isQuestsReset;

        // PORTED_RVA: 0x5bca388
        public ShopInboxAbonementItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bca390
        public override void Update(IEntity player)
        {
            IShopAbonementDescription abonementDescription = player.Context.References.ShopAbonementsDescriptions[_description.StackId];
            if (player.Context.TsNow.Now <= GetExpiringTs(player) && !abonementDescription.IsLastLevel(player, Circuit.BattlePass))
            {
                return;
            }
            if (!_isQuestsReset)
            {
                abonementDescription.ResetQuestsReward.Award(player);
                _isQuestsReset = true;
            }
            if (!abonementDescription.HaveReadyRewards(player, Circuit.BattlePass))
            {
                CallEnded();
            }
        }
    }
}
