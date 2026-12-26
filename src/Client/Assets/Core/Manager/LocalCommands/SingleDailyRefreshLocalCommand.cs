// PORTED_CLASS: Assets.Core.Manager.LocalCommands.SingleDailyRefreshLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class SingleDailyRefreshLocalCommand : ActionLocalCommand
    {
        private readonly long _timerPeriod;

        // PORTED_RVA: 0x585e824
        public override string Type => "single_daily_refresh_local_command";

        // PORTED_RVA: 0x585e864
        public SingleDailyRefreshLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _timerPeriod = initNode.GetLong("timer_period", 0L);
        }

        // PORTED_RVA: 0x585e8dc
        public SingleDailyRefreshLocalCommand(IEntity entity, string actionDescriptionId, long timerPeriod) : base(entity, actionDescriptionId)
        {
            _timerPeriod = timerPeriod;
        }

        // PORTED_RVA: 0x585e914
        protected override void OnExecute()
        {
            if (Entity.Context.Player.PlayerShops.GetShop("single_daily_shop") is SingleDailyShop singleDailyShop && _timerPeriod == singleDailyShop.CurrentPeriod)
            {
                singleDailyShop.RefreshShop(true);
            }
        }

        // PORTED_RVA: 0x585ea78
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("timer_period", _timerPeriod);
        }
    }
}
