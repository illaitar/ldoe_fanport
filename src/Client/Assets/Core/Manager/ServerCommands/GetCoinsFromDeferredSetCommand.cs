// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromDeferredSetCommand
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
    public class GetCoinsFromDeferredSetCommand : ClientCommand
    {
        private readonly string _serverResourceId;
        private readonly int _priceAmount;
        private readonly long _inboxItemUid;
        private readonly int _gotCoinsRewardCount;
        private readonly DoublePrivate _lastTakeTs;
        private readonly string _stackId;

        // PORTED_RVA: 0x57dd82c
        public override string Type => "get_coins_from_deferred_set";

        // PORTED_RVA: 0x57dd86c
        public GetCoinsFromDeferredSetCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _inboxItemUid = initNode.GetLong("inbox_item_uid", 0L);
            _gotCoinsRewardCount = initNode.GetInt("got_coins_reward_count", 0);
            _serverResourceId = initNode.GetString("server_resource", "coins");
            _lastTakeTs = new DoublePrivate(initNode.GetDouble("last_take_ts", player.LastSaveTs.Value));
            _stackId = initNode.GetString("stack_id", "");
        }

        // PORTED_RVA: 0x57dda64
        public GetCoinsFromDeferredSetCommand(Player player, string serverResourceId, int amount, long inboxItemUid, int gotCoinsRewardCount, string stackId) : base(player)
        {
            _serverResourceId = serverResourceId;
            _priceAmount = amount;
            _inboxItemUid = inboxItemUid;
            _gotCoinsRewardCount = gotCoinsRewardCount;
            _lastTakeTs = new DoublePrivate(player.GetNowTs());
            _stackId = stackId;
        }

        // PORTED_RVA: 0x57ddb54
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57ddb5c
        protected override void OnExecute(IValue value)
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57ddc94
        protected override void OnFailExecute()
        {
            AwardClientRewards();
        }

        // PORTED_RVA: 0x57ddc98
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57ddd58
        public override IMessage GetMessage()
        {
            return new GetResourceCausedByLimitMessage(_priceAmount, _serverResourceId, "deffered", _stackId);
        }

        // PORTED_RVA: 0x57ddb60
        private void AwardClientRewards()
        {
            if (_player.ShopInbox.GetItem(_inboxItemUid) is ShopInboxDefferedSetItem item)
            {
                item.AwardRewards(_player, _gotCoinsRewardCount, _lastTakeTs.GetValue());
            }
        }

        // PORTED_RVA: 0x57ddde8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _priceAmount);
            writer.NextValue();
            writer.WriteKeyValue("server_resource", _serverResourceId);
            writer.NextValue();
            writer.WriteKeyValue("inbox_item_uid", _inboxItemUid);
            writer.NextValue();
            writer.WriteKeyValue("got_coins_reward_count", _gotCoinsRewardCount);
            writer.NextValue();
            writer.WriteKeyValue("stack_id", _stackId);
            writer.WriteDictionaryEnd();
        }
    }
}
