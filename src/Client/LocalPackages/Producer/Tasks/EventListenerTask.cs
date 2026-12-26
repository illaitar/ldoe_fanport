// PORTED_CLASS: LocalPackages.Producer.Tasks.EventListenerTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class EventListenerTask : ProducerTask<GameEventListenerTaskDescription>
    {
        private GameEventsManager _gameEventsManager;
        private bool _hasCounter;
        private int _counter;
        private int _targetCount;
        private string _eventId;
        private string _counterKey;
        private bool _hasCounterKey;

        // PORTED_RVA: 0x4794f9c
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x4794bd0
        public EventListenerTask(GameEventListenerTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x4794c30
        protected override void OnStart()
        {
            _eventId = Values.Read("event_id", Description.EventId);
            if (string.IsNullOrEmpty(_eventId))
            {
                Fail();
                return;
            }

            int targetCount = Description.TargetCount.Read(Values);
            _counter = 0;
            _targetCount = targetCount;
            _hasCounter = targetCount > 0;
            if (_hasCounter && !_hasCounterKey)
            {
                _counterKey = Description.GetKey("Counter");
                _hasCounterKey = true;
            }

            _gameEventsManager = Context.GameEventsManager;
            if (_gameEventsManager == null)
            {
                Fail();
                return;
            }

            _gameEventsManager.Subscribe(_eventId, OnEventInvoked);
            _ = LogsTrace;
        }

        // PORTED_RVA: 0x4794eec
        public override string GetRuntimeDisplayValue()
        {
            if (!_hasCounter || TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            return _counter + "/" + _targetCount;
        }

        // PORTED_RVA: 0x4794fa4
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4794fa8
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x4794fb0
        protected override void OnStop()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x479506c
        protected override void OnComplete()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x4795070
        protected override void OnReset()
        {
            Unsubscribe();
            _hasCounter = false;
            _counter = 0;
            _targetCount = 0;
            _eventId = null;
        }

        // PORTED_RVA: 0x4794fb4
        private void Unsubscribe()
        {
            if (_gameEventsManager != null && !string.IsNullOrEmpty(_eventId))
            {
                _gameEventsManager.Unsubscribe(_eventId, OnEventInvoked);
                _gameEventsManager = null;
            }
        }

        // PORTED_RVA: 0x4795098
        private void OnEventInvoked(EventInvokeInfo invokeInfo)
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return;
            }

            if (!CheckEventFilter(invokeInfo))
            {
                return;
            }

            if (_hasCounter)
            {
                _counter++;
                if (!string.IsNullOrEmpty(_counterKey))
                {
                    Context?.Set(_counterKey, _counter);
                }

                if (_counter < _targetCount)
                {
                    return;
                }
            }

            Unsubscribe();
            Complete();
        }

        // PORTED_RVA: 0x4795218
        private bool CheckEventFilter(EventInvokeInfo invokeInfo)
        {
            IDictionary<string, object> eventFilter = Description.EventFilter;
            if (eventFilter == null || eventFilter.Count == 0)
            {
                return true;
            }

            return EventFilterMatcher.Matches(eventFilter, invokeInfo.GetTypedData<IGameEventData>());
        }
    }
}
