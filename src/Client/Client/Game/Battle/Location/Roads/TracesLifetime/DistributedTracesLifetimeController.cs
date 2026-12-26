// PORTED_CLASS: Client.Game.Battle.Location.Roads.TracesLifetime.DistributedTracesLifetimeController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Common.ReactCore;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class DistributedTracesLifetimeController : BaseCoreController, ITracesLifetimeController, IController
    {
        private readonly ITsNow _tsNow;
        private readonly References _references;
        private readonly Action<TracePoint> _removeTrace;
        private readonly LinkedList<TracePoint> _traces;
        private readonly double _updateTracesPeriod;
        private int _tracesCountToUpdate;
        private int _updatedTracesCount;
        private double _elapsedTime;
        private LinkedListNode<TracePoint> _currentTracePointNode;

        // PORTED_RVA: 0x52581fc
        public DistributedTracesLifetimeController(ITsNow tsNow, References references, Action<TracePoint> removeTrace, double updateTracesPeriod)
        {
            _tsNow = tsNow;
            _references = references;
            _removeTrace = removeTrace;
            _updateTracesPeriod = updateTracesPeriod;
            _traces = new LinkedList<TracePoint>();
        }

        // PORTED_RVA: 0x52582d8
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x52582dc
        public void AddTrace(TracePoint trace)
        {
            _traces.AddLast(trace);
        }

        // PORTED_RVA: 0x5258358
        public void Update(double deltaTime)
        {
            if (!_inited || _traces.Count == 0)
            {
                return;
            }
            if (_tracesCountToUpdate <= _updatedTracesCount || _currentTracePointNode == null)
            {
                _currentTracePointNode = _traces.First;
                _tracesCountToUpdate = _traces.Count;
                _updatedTracesCount = 0;
                _elapsedTime = 0d;
            }
            _elapsedTime += deltaTime;
            int targetCount = Math.Min((int)Math.Ceiling(_elapsedTime / _updateTracesPeriod * _tracesCountToUpdate), _tracesCountToUpdate);
            while (_updatedTracesCount < targetCount)
            {
                if (_currentTracePointNode == null)
                {
                    return;
                }
                LinkedListNode<TracePoint> next = _currentTracePointNode.Next;
                TracePoint trace = _currentTracePointNode.Value;
                double duration = trace.OverrideDuration > 0d
                    ? trace.OverrideDuration
                    : _references.TraceDescriptions[trace.IntId].Duration;
                if (_tsNow.Now - trace.CreatingTime > duration)
                {
                    _removeTrace(trace);
                    _traces.Remove(_currentTracePointNode);
                }
                _currentTracePointNode = next;
                _updatedTracesCount++;
            }
        }

        // PORTED_RVA: 0x52586ac
        public void RemoveAll()
        {
            _traces.Clear();
        }

        // PORTED_RVA: 0x52586fc
        protected override void OnDeactivate()
        {
        }
    }
}
