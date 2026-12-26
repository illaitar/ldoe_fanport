// PORTED_CLASS: Assets.Core.Manager.LocalCommands.DailyLoginAdsLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class DailyLoginAdsLocalCommand : ActionLocalCommand
    {
        private readonly int _adsLastIntervalUsed;
        private readonly long _currentPeriodEndTs;

        // PORTED_RVA: 0x585c0cc
        public override string Type => "daily_login_ads_local_command";

        // PORTED_RVA: 0x585c10c
        public DailyLoginAdsLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _adsLastIntervalUsed = initNode.GetInt("ads_last_interval_used", 0);
            _currentPeriodEndTs = initNode.GetLong("current_period_end_ts", 0L);
        }

        // PORTED_RVA: 0x585c1b8
        public DailyLoginAdsLocalCommand(IEntity entity, string actionDescriptionId, int adsLastIntervalUsed, long currentPeriodEndTs) : base(entity, actionDescriptionId)
        {
            _adsLastIntervalUsed = adsLastIntervalUsed;
            _currentPeriodEndTs = currentPeriodEndTs;
        }

        // PORTED_RVA: 0x585c200
        public override void Execute()
        {
            if (!(Entity.Context.TsNow.Now > _currentPeriodEndTs))
            {
                base.Execute();
            }
        }

        // PORTED_RVA: 0x585c33c
        protected override void OnExecute()
        {
            Entity.Context.Player.DailyLogin.SetAdsTs(_adsLastIntervalUsed);
        }

        // PORTED_RVA: 0x585c400
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("ads_last_interval_used", _adsLastIntervalUsed);
            writer.NextValue();
            writer.WriteKeyValue("current_period_end_ts", _currentPeriodEndTs);
        }
    }
}
