// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SingleDailySyncClientCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public class SingleDailySyncClientCommand : SyncClientCommand
    {
        private readonly string _slotId;
        private readonly long _timerPeriod;

        // PORTED_RVA: 0x57e5db0
        public override string Type => "single_daily_sync_command";

        // PORTED_RVA: 0x57e5df0
        public SingleDailySyncClientCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
            _slotId = initNode.GetString("slot_id", "");
            _timerPeriod = initNode.GetLong("timer_period", 0L);
        }

        // PORTED_RVA: 0x57e60b0
        public SingleDailySyncClientCommand(string slotId, long timerPeriod, string placeAnalytics, Player player, ISyncPriceAction action, Action executeCallback = null, Action failExecuteCallback = null, string itemAnalytics = "", string itemAmountAnalytics = "")
            : base(placeAnalytics, player, action, executeCallback, failExecuteCallback, itemAnalytics, itemAmountAnalytics)
        {
            _slotId = slotId;
            _timerPeriod = timerPeriod;
        }

        // PORTED_RVA: 0x57e651c
        protected override void OnExecute(IValue value)
        {
            base.OnExecute(value);
            if (_player.PlayerShops.GetShop("single_daily_shop") is SingleDailyShop singleDailyShop)
            {
                singleDailyShop.SetClaimedSlot(_slotId, _timerPeriod);
            }
        }

        // PORTED_RVA: 0x57e6750
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            base.OnSerialize(writer, false);
            writer.NextValue();
            writer.WriteKeyValue("slot_id", _slotId);
            writer.NextValue();
            writer.WriteKeyValue("timer_period", _timerPeriod);
        }
    }
}
