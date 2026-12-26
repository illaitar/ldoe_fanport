// PORTED_CLASS: Assets.Core.Manager.LocalCommands.SingleDailyLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class SingleDailyLocalCommand : ActionLocalCommand
    {
        private readonly string _slotId;
        private readonly long _timerPeriod;

        // PORTED_RVA: 0x585e374
        public override string Type => "single_daily_local_command";

        // PORTED_RVA: 0x585e3b4
        public SingleDailyLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _slotId = initNode.GetString("slot_id", "");
            _timerPeriod = initNode.GetLong("timer_period", 0L);
        }

        // PORTED_RVA: 0x585e480
        public SingleDailyLocalCommand(IEntity entity, string actionDescriptionId, string slotId, long timerPeriod) : base(entity, actionDescriptionId)
        {
            _slotId = slotId;
            _timerPeriod = timerPeriod;
        }

        // PORTED_RVA: 0x585e4d4
        protected override void OnExecute()
        {
            if (Entity.Context.Player.PlayerShops.GetShop("single_daily_shop") is SingleDailyShop singleDailyShop)
            {
                singleDailyShop.SetClaimedSlot(_slotId, _timerPeriod);
            }
        }

        // PORTED_RVA: 0x585e608
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("slot_id", _slotId);
            writer.NextValue();
            writer.WriteKeyValue("timer_period", _timerPeriod);
        }
    }
}
