using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Core.Models.Typed;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class VoidTracesLifetimeControllerDescription : TypedDescription, ITracesLifetimeControllerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        public VoidTracesLifetimeControllerDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        public ITracesLifetimeController CreateController(ITsNow tsNow, References references, Action<TracePoint> removeTrace)
        {
            return VoidTracesLifetimeController.Instance;
        }
    }
}
