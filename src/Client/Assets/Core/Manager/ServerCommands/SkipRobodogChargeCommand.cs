// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SkipRobodogChargeCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SkipRobodogChargeCommand : ClientCommand
    {
        private readonly string _resourceId;
        private readonly int _skipAmount;
        private readonly string _placeAnalytics;
        private readonly long _ts;
        private readonly string _itemAnalytics = "skip_robodog_charge";
        private readonly string _currency = "coins";

        // PORTED_RVA: 0x57e8d04
        public override string Type => "skip_robodog_charge_command";

        // PORTED_RVA: 0x57e8d44
        public SkipRobodogChargeCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
        }

        // PORTED_RVA: 0x57e8e5c
        public SkipRobodogChargeCommand(string placeAnalytics, Player player, int skipAmount, string resourceId) : base(player)
        {
            _skipAmount = skipAmount;
            _resourceId = resourceId;
            _placeAnalytics = placeAnalytics;
            _ts = (long)player.TsNow.Now;
            CrashlyticsManager.SpendGold(_itemAnalytics);
        }

        // PORTED_RVA: 0x57e8ff0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57e934c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e9354
        protected override void OnExecute(IValue value)
        {
            _player.RobodogModel.SkipCharge();
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _skipAmount);
        }

        // PORTED_RVA: 0x57e93dc
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e93e0
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e94a0
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _skipAmount);
        }
    }
}
