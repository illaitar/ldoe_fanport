// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InboxItemExistsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InboxItemExistsRequirement : Requirement
    {
        private readonly string _item;

        // PORTED_RVA: 0x4763a38
        public InboxItemExistsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _item = descrNode.GetString("item", "");
        }

        // PORTED_RVA: 0x4763aec
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IShopInbox shopInbox = entity.Get<IShopInbox>("shop_inbox");
            for (int i = 0; i < shopInbox.Items.Count; i++)
            {
                IShopInboxItem item = shopInbox.Items[i];
                if (item.Description.Id == _item && item.Check(entity))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
