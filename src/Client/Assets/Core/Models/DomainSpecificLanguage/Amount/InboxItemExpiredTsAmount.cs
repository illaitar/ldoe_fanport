// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InboxItemExpiredTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class InboxItemExpiredTsAmount : Amount
    {
        private readonly string _item;

        // PORTED_RVA: 0x47d3fb4
        public InboxItemExpiredTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _item = descrNode.GetString("item", string.Empty);
        }

        // PORTED_RVA: 0x47d4040
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IShopInboxItem item = entity.Get<IShopInbox>("shop_inbox").GetItem(_item);
            return item != null && item.IsExpirable(entity) ? item.GetExpiringTs(entity) : 0.0;
        }
    }
}
