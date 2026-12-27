// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxGachaItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxGachaItem : ShopInboxItem
    {
        // PORTED_RVA: 0x5bca38c
        public ShopInboxGachaItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bcb818
        public override void Take(IEntity player)
        {
            int oldValue = _privateCount.GetValue();
            _privateCount.SetValue(oldValue - 1);
            CallChanged(oldValue, _privateCount.GetValue());
            if (_privateCount.GetValue() <= 0)
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bcf0b8
        public override void Update(IEntity player)
        {
            if (!Check(player))
            {
                CallEnded();
            }
        }
    }
}
