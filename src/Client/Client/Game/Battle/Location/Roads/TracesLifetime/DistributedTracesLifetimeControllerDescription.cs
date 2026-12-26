// PORTED_CLASS: Client.Game.Battle.Location.Roads.TracesLifetime.DistributedTracesLifetimeControllerDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class DistributedTracesLifetimeControllerDescription : TypedDescription, ITracesLifetimeControllerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5258700
        public double UpdateTracesPeriod { get; }

        // PORTED_RVA: 0x5258708
        public DistributedTracesLifetimeControllerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            UpdateTracesPeriod = descrNode.GetDouble("update_traces_period", 0d);
        }

        // PORTED_RVA: 0x5258790
        public ITracesLifetimeController CreateController(ITsNow tsNow, References references, Action<TracePoint> removeTrace)
        {
            return new DistributedTracesLifetimeController(tsNow, references, removeTrace, UpdateTracesPeriod);
        }
    }
}
