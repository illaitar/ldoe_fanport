// PORTED_CLASS: Assets.Core.Models.Resources.Description.GlobalTimerRecoveryPeriodDescription
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.TsNow;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.Resources.Description
{
    public sealed class GlobalTimerRecoveryPeriodDescription : TypedDescription, IRecoveryPeriodDescription
    {
        private readonly string _globalTimerId;

        // PORTED_RVA: 0x5c3fca4
        public int Amount => (int)GlobalTimer.Duration.TotalSeconds;

        // PORTED_RVA: 0x5c3fda8
        private IGlobalTimer GlobalTimer => GameManager.Instance.EntityContext.GlobalTimersModelView.GlobalTimers[_globalTimerId];

        // PORTED_RVA: 0x5c3fe9c
        public GlobalTimerRecoveryPeriodDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _globalTimerId = descrNode.GetString("global_timer_id", "");
        }

        // PORTED_RVA: 0x5c3ff40
        public bool TryGetRecoveryInfo(ITsNow now, long lastRecoveryTs, out ValueTuple<int, long> result)
        {
            result = new ValueTuple<int, long>(0, 0L);
            (_, int completedPeriods) = GlobalTimer.GetCompletionInfo(TimeSpan.FromSeconds(lastRecoveryTs));
            if (completedPeriods != 0)
            {
                result = new ValueTuple<int, long>(completedPeriods, (long)now.Now);
            }

            return completedPeriods != 0;
        }
    }
}
