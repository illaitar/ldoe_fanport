// PORTED_CLASS: Assets.Core.Models.GlobalTimers.FixedTimeSpanDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class FixedTimeSpanDescription : TypedDescription, ITimeSpanDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5dc4988
        public bool Utc { get; }

        // PORTED_RVA: 0x5dc4990
        public TimeSpan BeginTs { get; }

        // PORTED_RVA: 0x5dc4998
        public TimeSpan EndTs { get; }

        // PORTED_RVA: 0x5dc49a0
        public FixedTimeSpanDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Utc = descrNode.GetBool("utc", true);
            BeginTs = TimeSpan.FromSeconds(descrNode.GetLong("begin_ts"));
            EndTs = TimeSpan.FromSeconds(descrNode.GetLong("end_ts"));
        }

        // PORTED_RVA: 0x5dc4ac4
        public IGlobalTimer CreateGlobalTimer(string id, IGlobalTimerNow now)
        {
            TimeSpanProvider provider = TimeSpanProvider.TimeZoneTimeSpan(Utc, BeginTs, EndTs - BeginTs);
            return new FixedGlobalTimer(id, now, provider);
        }
    }
}
