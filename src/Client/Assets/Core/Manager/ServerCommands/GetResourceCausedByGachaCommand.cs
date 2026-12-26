// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetResourceCausedByGachaCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Shop.ShopGacha;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetResourceCausedByGachaCommand : ClientCommand
    {
        protected readonly string GachaId;
        protected readonly string ResourceId;
        protected readonly int ResourceAmount;

        // PORTED_RVA: 0x57e05c4
        public override string Type => "get_resource_caused_by_gacha";

        // PORTED_RVA: 0x57dc860
        public GetResourceCausedByGachaCommand(Player player, string gachaId, string resourceId, int resourceAmount) : base(player)
        {
            GachaId = gachaId;
            ResourceId = resourceId;
            ResourceAmount = resourceAmount;
        }

        // PORTED_RVA: 0x57dc758
        public GetResourceCausedByGachaCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            GachaId = initNode.GetString("gacha_id", "");
        }

        // PORTED_RVA: 0x57e0604
        protected override bool Check(IValue value)
        {
            return _player.ShopDotaGachas.ContainsKey(GachaId);
        }

        // PORTED_RVA: 0x57e0660
        protected override void OnExecute(IValue value)
        {
            IShopInbox shopInbox = _player.Get<IShopInbox>("shop_inbox");
            if (_player.ShopDotaGachas.TryGetValue(GachaId, out IShopDotaGacha value2))
            {
                IShopInboxItem item = shopInbox.GetItem(value2.Description.InboxItemId);
                if (item != null)
                {
                    item.Take(_player);
                    value2.AwardGachaRewards(_player);
                }
            }
        }

        // PORTED_RVA: 0x57e096c
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e0970
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e0a30
        public override IMessage GetMessage()
        {
            return new GetResourceCausedByLimitMessage(ResourceAmount, ResourceId, "gacha", GachaId);
        }

        // PORTED_RVA: 0x57e0abc
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("gacha_id", GachaId);
            writer.WriteDictionaryEnd();
        }
    }
}
