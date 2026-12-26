using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Core.Models.Typed;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class PerFrameTracesLifetimeControllerDescription : TypedDescription, ITracesLifetimeControllerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        public PerFrameTracesLifetimeControllerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        public ITracesLifetimeController CreateController(ITsNow tsNow, References references, Action<TracePoint> removeTrace)
        {
            return new PerFrameTracesLifetimeController(tsNow, references, removeTrace);
        }
    }
}
