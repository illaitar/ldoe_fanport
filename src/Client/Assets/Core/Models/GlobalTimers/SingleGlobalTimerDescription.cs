// PORTED_CLASS: Assets.Core.Models.GlobalTimers.SingleGlobalTimerDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.TsNow;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class SingleGlobalTimerDescription : TypedDescription, IGlobalTimerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private sealed class SingleGlobalTimerNow : IGlobalTimerNow
        {
            private readonly ITsNow _now;

            // PORTED_RVA: 0x5dc5228
            public TimeSpan TsNow => TimeSpan.FromSeconds(_now.Now);

            // PORTED_RVA: 0x5dc51f8
            public SingleGlobalTimerNow(ITsNow now)
            {
                _now = now;
            }
        }

        // PORTED_RVA: 0x5dc4fd4
        public ITimeSpanDescription Timespan { get; }

        // PORTED_RVA: 0x5dc4fdc
        public SingleGlobalTimerDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Timespan = BuildTypedDescription<ITimeSpanDescription>(Id, descrNode.GetNode("timespan"));
        }

        // PORTED_RVA: 0x5dc508c
        public IGlobalTimer CreateGlobalTimer(string id, IEntityContext context)
        {
            return Timespan.CreateGlobalTimer(id, new SingleGlobalTimerNow(context.TsNow));
        }
    }
}
