// PORTED_CLASS: Client.Models.Users.EventModel.EventModelSystemProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Ecs.System;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelSystemProvider : BaseCoreController
    {
        private readonly EventModelStorage _storage;
        private readonly Dictionary<IAvailabilityObserver, EventModelRuleDescription> _eventModelRuleObservers;
        private readonly SystemContainer<IEventModel> _systemContainer;

        // PORTED_RVA: 0x4a24664
        public EventModelSystemProvider(Player player, EventModelStorage storage, Descriptions<EventModelRuleDescription> rules)
        {
            _storage = storage;
            _eventModelRuleObservers = new Dictionary<IAvailabilityObserver, EventModelRuleDescription>(rules.Count);
            _systemContainer = new SystemContainer<IEventModel>("event_model_systems", new List<System<IEventModel>>());
            foreach (EventModelRuleDescription rule in rules.Values)
            {
                _eventModelRuleObservers.Add(rule.BuildAvailabilityObserver(player), rule);
            }
        }

        // PORTED_RVA: 0x4a2495c
        protected override void OnActivate()
        {
            foreach (KeyValuePair<IAvailabilityObserver, EventModelRuleDescription> pair in _eventModelRuleObservers)
            {
                UpdateEventModelState(pair.Key, pair.Value);
            }
            AttachEventModelObservers();
        }

        // PORTED_RVA: 0x4a24ee0
        protected override void OnDeactivate()
        {
            DetachEventModelObservers();
            _systemContainer.Clear();
        }

        // PORTED_RVA: 0x4a24b1c
        private void AttachEventModelObservers()
        {
            foreach (KeyValuePair<IAvailabilityObserver, EventModelRuleDescription> pair in _eventModelRuleObservers)
            {
                IAvailabilityObserver observer = pair.Key;
                observer.Attach();
                observer.GlobalTimerCompleted += OnGlobalTimerCompleted;
                observer.Completed += OnAvailableChanged;
                observer.Incompleted += OnAvailableChanged;
            }
        }

        // PORTED_RVA: 0x4a24f38
        private void DetachEventModelObservers()
        {
            foreach (KeyValuePair<IAvailabilityObserver, EventModelRuleDescription> pair in _eventModelRuleObservers)
            {
                IAvailabilityObserver observer = pair.Key;
                observer.GlobalTimerCompleted -= OnGlobalTimerCompleted;
                observer.Completed -= OnAvailableChanged;
                observer.Incompleted -= OnAvailableChanged;
                observer.Detach();
            }
        }

        // PORTED_RVA: 0x4a252fc
        public SystemContainer<IEventModel> GetEventModelSystem()
        {
            return _systemContainer;
        }

        // PORTED_RVA: 0x4a25304
        private void OnGlobalTimerCompleted(IAvailabilityObserver availabilityObserver)
        {
            EventModelRuleDescription rule = _eventModelRuleObservers[availabilityObserver];
            EventModelDecorator eventModelDecorator = _storage.GetOrCreateDecorator(rule.Id);
            DisposeEventModel(eventModelDecorator, rule);
            UpdateEventModelState(availabilityObserver, eventModelDecorator, rule);
        }

        // PORTED_RVA: 0x4a25500
        private void OnAvailableChanged(IAvailabilityObserver availabilityObserver)
        {
            EventModelRuleDescription rule = _eventModelRuleObservers[availabilityObserver];
            UpdateEventModelState(availabilityObserver, _storage.GetOrCreateDecorator(rule.Id), rule);
        }

        // PORTED_RVA: 0x4a24ad0
        private void UpdateEventModelState(IAvailabilityObserver availabilityObserver, EventModelRuleDescription rule)
        {
            UpdateEventModelState(availabilityObserver, _storage.GetOrCreateDecorator(rule.Id), rule);
        }

        // PORTED_RVA: 0x4a2541c
        private void UpdateEventModelState(IAvailabilityObserver availabilityObserver, EventModelDecorator eventModelDecorator, EventModelRuleDescription rule)
        {
            if (availabilityObserver.Check())
            {
                InitEventModel(eventModelDecorator, rule);
            }
            else
            {
                DisposeEventModel(eventModelDecorator, rule);
            }
        }

        // PORTED_RVA: 0x4a25568
        private void InitEventModel(EventModelDecorator eventModelDecorator, EventModelRuleDescription rule)
        {
            eventModelDecorator.Init();
            if (!_systemContainer.TryGetSystem(rule.Id, out System<IEventModel> system))
            {
                system = rule.CreateSystem();
                _systemContainer.AddSystem(system);
                system.Add(eventModelDecorator.Model);
            }
        }

        // PORTED_RVA: 0x4a253a8
        private void DisposeEventModel(EventModelDecorator eventModelDecorator, EventModelRuleDescription rule)
        {
            eventModelDecorator.Dispose();
            _systemContainer.RemoveSystem(rule.Id);
        }
    }
}
