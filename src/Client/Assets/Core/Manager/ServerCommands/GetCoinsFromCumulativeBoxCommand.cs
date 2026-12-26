// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromCumulativeBoxCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetCoinsFromCumulativeBoxCommand : ClientCommand
    {
        private readonly int _priceAmount;
        private readonly string _inboxCumulativeBoxId;

        // PORTED_RVA: 0x57dd118
        public override string Type => "get_coins_from_cumulative_box";

        // PORTED_RVA: 0x57dd158
        public GetCoinsFromCumulativeBoxCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _inboxCumulativeBoxId = initNode.GetString("box_id", "");
        }

        // PORTED_RVA: 0x57dd21c
        public GetCoinsFromCumulativeBoxCommand(Player player, int amount, string inboxCumulativeBoxId) : base(player)
        {
            _inboxCumulativeBoxId = inboxCumulativeBoxId;
            _priceAmount = amount;
        }

        // PORTED_RVA: 0x57dd250
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _priceAmount);
            writer.NextValue();
            writer.WriteKeyValue("box_id", _inboxCumulativeBoxId);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57dd5ac
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57dd5b4
        protected override void OnExecute(IValue value)
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57dd6c8
        protected override void OnFailExecute()
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57dd6cc
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57dd78c
        public override IMessage GetMessage()
        {
            return new GetResourceCausedByLimitMessage(_priceAmount, "coins", "cumulative_pack", _inboxCumulativeBoxId);
        }

        // PORTED_RVA: 0x57dd5b8
        private void AwardClientRewards()
        {
            if (_player.ShopInbox.GetItem(_inboxCumulativeBoxId) is ShopInboxCumulativeBoxItem item)
            {
                item.AwardBoxRewards(_player);
            }
        }
    }
}
