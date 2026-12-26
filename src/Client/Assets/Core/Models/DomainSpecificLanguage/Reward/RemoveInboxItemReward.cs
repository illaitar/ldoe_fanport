// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveInboxItemReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveInboxItemReward : Reward
    {
        private readonly HashSet<string> _removeItems;

        // PORTED_RVA: 0x4713d28
        public RemoveInboxItemReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _removeItems = descrNode.GetHashSetString("remove_items");
        }

        // PORTED_RVA: 0x4713d9c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IShopInbox inbox = entity.Get<IShopInbox>("shop_inbox");
            List<IShopInboxItem> toRemove = new List<IShopInboxItem>();
            foreach (IShopInboxItem item in inbox.Items)
            {
                if (_removeItems.Contains(item.Description.Id))
                {
                    toRemove.Add(item);
                }
            }

            foreach (IShopInboxItem item in toRemove)
            {
                inbox.RemoveItem(item);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
