// PORTED_CLASS: Assets.Core.Manager.ServerCommands.Commands.BuyDailyShopSlotCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands.Commands
{
    public class BuyDailyShopSlotCommand : ClientCommand
    {
        private readonly string _slot;
        private readonly bool _isReserve;
        private readonly long _period;
        private readonly string _skinGroup;
        private readonly string _skin;

        // PORTED_RVA: 0x57f3658
        public override string Type => "buy_daily_shop_slot";

        // PORTED_RVA: 0x57f3698
        public BuyDailyShopSlotCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _slot = initNode.GetString("slot", "");
            _isReserve = initNode.GetBool("reserve", false);
            _period = initNode.GetLong("period", 0L);
            _skinGroup = initNode.GetString("group", "");
            _skin = initNode.GetString("skin", "");
        }

        // PORTED_RVA: 0x57f3810
        public BuyDailyShopSlotCommand(Player player, string slot, bool isReserve, long period, string skinGroup, string skin) : base(player)
        {
            _slot = slot;
            _isReserve = isReserve;
            _period = period;
            _skinGroup = skinGroup;
            _skin = skin;
        }

        // PORTED_RVA: 0x57f3888
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("slot", _slot);
            writer.NextValue();
            writer.WriteKeyValue("reserve", _isReserve);
            writer.NextValue();
            writer.WriteKeyValue("period", _period);
            writer.NextValue();
            writer.WriteKeyValue("group", _skinGroup);
            writer.NextValue();
            writer.WriteKeyValue("skin", _skin);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57f3e7c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57f3e84
        protected override void OnExecute(IValue value)
        {
            if (!string.IsNullOrEmpty(_skinGroup) && !string.IsNullOrEmpty(_skin))
            {
                _player.Context.References.SyncSkinGroupDescriptions[_skinGroup].GetSkin(_skin).UnlockReward.Award(_player);
            }
        }

        // PORTED_RVA: 0x57f3fb4
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57f3fb8
        public override bool CheckValidation(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57f3fc0
        public override IMessage GetMessage()
        {
            return new BuyDailyShopSlotMessage(_slot, _isReserve, _period);
        }
    }
}
