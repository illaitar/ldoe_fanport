// PORTED_CLASS: Assets.Core.Models.GlobalTimers.PeriodicTimeSpanDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class PeriodicTimeSpanDescription : TypedDescription, ITimeSpanDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5dc4bcc
        public bool Utc { get; }

        // PORTED_RVA: 0x5dc4bd4
        public TimeSpan BeginTs { get; }

        // PORTED_RVA: 0x5dc4bdc
        public TimeSpan Period { get; }

        // PORTED_RVA: 0x5dc4be4
        public PeriodicTimeSpanDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Utc = descrNode.GetBool("utc", true);
            BeginTs = TimeSpan.FromSeconds(descrNode.GetLong("begin_ts"));
            Period = TimeSpan.FromSeconds(descrNode.GetInt("period"));
        }

        // PORTED_RVA: 0x5dc4d08
        public IGlobalTimer CreateGlobalTimer(string id, IGlobalTimerNow now)
        {
            TimeSpanProvider provider = TimeSpanProvider.TimeZoneTimeSpan(Utc, BeginTs, Period);
            return new PeriodicGlobalTimer(id, now, provider);
        }
    }
}
