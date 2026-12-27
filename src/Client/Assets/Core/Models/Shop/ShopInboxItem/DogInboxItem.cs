// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.DogInboxItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class DogInboxItem : ShopInboxItem
    {
        // PORTED_RVA: 0x5bc9740
        public DogInboxItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bc99a8
        public override void Take(IEntity player)
        {
            int oldValue = _privateCount.GetValue();
            _privateCount.SetValue(oldValue - 1);
            CallChanged(oldValue, _privateCount.GetValue());
            if (!Check(player))
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bc9ab4
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }
    }
}
