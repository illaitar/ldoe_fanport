// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InboxItemStartTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class InboxItemStartTsAmount : Amount
    {
        private readonly string _item;

        // PORTED_RVA: 0x47d4290
        public InboxItemStartTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _item = descrNode.GetString("item", string.Empty);
        }

        // PORTED_RVA: 0x47d431c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IShopInboxItem item = entity.Get<IShopInbox>("shop_inbox").GetItem(_item);
            return item != null ? item.StartTs : 0.0;
        }
    }
}
