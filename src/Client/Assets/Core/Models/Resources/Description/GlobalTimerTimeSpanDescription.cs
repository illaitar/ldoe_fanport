// PORTED_CLASS: Assets.Core.Models.Resources.Description.GlobalTimerTimeSpanDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public sealed class GlobalTimerTimeSpanDescription : TypedDescription, ITimeSpanDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _globalTimerId;

        // PORTED_RVA: 0x5c3f1ac
        public GlobalTimerTimeSpanDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _globalTimerId = descrNode.GetString("global_timer_id", "");
        }

        // PORTED_RVA: 0x5c3f250
        public TimeSpan GetBeginTs(EntityContext context)
        {
            return context.GlobalTimersModelView.GlobalTimers[_globalTimerId].BeginTs;
        }

        // PORTED_RVA: 0x5c3f384
        public TimeSpan GetPeriod(EntityContext context)
        {
            return context.GlobalTimersModelView.GlobalTimers[_globalTimerId].Duration;
        }
    }
}
