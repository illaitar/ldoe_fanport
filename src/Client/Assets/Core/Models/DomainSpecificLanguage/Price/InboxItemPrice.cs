// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.InboxItemPrice
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class InboxItemPrice : Price
    {
        // PORTED_RVA: 0x45096a4
        public string InboxItemId { get; }

        // PORTED_RVA: 0x45096ac
        public IAmount Amount { get; }

        // PORTED_RVA: 0x45096b4
        public string CustomPriceSpriteId { get; }

        // PORTED_RVA: 0x45096bc
        public InboxItemPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            InboxItemId = descrNode.GetString("inbox_item");
            Amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
            CustomPriceSpriteId = descrNode.GetString("custom_price_sprite_id");
        }

        // PORTED_RVA: 0x45098a8
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            List<IShopInboxItem> items = entity.Context.Player.ShopInbox.GetItems(InboxItemId);
            int num = 0;
            foreach (IShopInboxItem item in items)
            {
                num += item.Count;
            }

            return (double)num >= Amount.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x4509bfc
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            Player player = entity.Context.Player;
            List<IShopInboxItem> items = player.ShopInbox.GetItems(InboxItemId);
            int num = (int)Amount.Generate(entity, arguments);
            foreach (IShopInboxItem item in items)
            {
                if (item.Count > num)
                {
                    item.ChangeAmount(player, item.Count - num);
                    num = 0;
                    break;
                }

                item.ChangeAmount(player, 0);
                num -= item.Count;
                if (num <= 0)
                {
                    break;
                }
            }

            return new PaymentResult(num <= 0);
        }
    }
}
