using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Common.ReactCore;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class PerFrameTracesLifetimeController : BaseCoreController, ITracesLifetimeController, IController
    {
        private readonly ITsNow _tsNow;
        private readonly References _references;
        private readonly Action<TracePoint> _removeTrace;
        private readonly LinkedList<TracePoint> _traces;

        public PerFrameTracesLifetimeController(ITsNow tsNow, References references, Action<TracePoint> removeTrace)
        {
            _tsNow = tsNow;
            _references = references;
            _removeTrace = removeTrace;
            _traces = new LinkedList<TracePoint>();
        }

        protected override void OnActivate()
        {
        }

        public void AddTrace(TracePoint trace)
        {
            _traces.AddLast(trace);
        }

        public void Update(double deltaTime)
        {
            if (!_inited || _traces.Count == 0)
            {
                return;
            }
            LinkedListNode<TracePoint> current = _traces.First;
            while (current != null)
            {
                LinkedListNode<TracePoint> next = current.Next;
                TracePoint trace = current.Value;
                double duration = trace.OverrideDuration > 0d ? trace.OverrideDuration : trace.TraceDescription.Duration;
                if (_tsNow.Now - trace.CreatingTime > duration)
                {
                    _removeTrace(trace);
                    _traces.Remove(current);
                }
                current = next;
            }
        }

        public void RemoveAll()
        {
            _traces.Clear();
        }

        protected override void OnDeactivate()
        {
        }
    }
}
