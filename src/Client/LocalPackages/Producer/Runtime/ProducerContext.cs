// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerContext
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Kefir.Blackboard;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public class ProducerContext : IProducerContext, IProducerNumericContext
    {
        private sealed class SystemTimeProducerClock : IProducerClock
        {
            // PORTED_RVA: 0x5d8e904
            public float Now => Time.time;

            // PORTED_RVA: 0x5d8e5f0
            public SystemTimeProducerClock()
            {
            }
        }

        public const string ProducerContextKey = "producer_context";

        // PORTED_RVA: 0x5d8ddd8
        // PORTED_RVA: 0x5d8de88
        public event Action<string> BlackboardStructureChanged;

        // PORTED_RVA: 0x5d8df38
        public IEntityContext EntityContext { get; }

        // PORTED_RVA: 0x5d8df40
        public IEntity Entity { get; }

        // PORTED_RVA: 0x5d8df48
        public IArguments Arguments { get; }

        // PORTED_RVA: 0x5d8df50
        public LocationModel Location => EntityContext?.Location;

        // PORTED_RVA: 0x5d8e000
        public GameEventsManager GameEventsManager { get; }

        // PORTED_RVA: 0x5d8e008
        public SpawnedEntitiesTracker EntityTracker { get; } = new SpawnedEntitiesTracker();

        // PORTED_RVA: 0x5d8e010
        public ProducerBlackboardLinks BlackboardLinks { get; }

        // PORTED_RVA: 0x5d8e018
        // PORTED_RVA: 0x5d8e020
        public ProducerScope Scope { get; private set; }

        // PORTED_RVA: 0x5d8e028
        public IProducerClock Clock { get; }

        private readonly Blackboard _blackboard = new Blackboard();

        // PORTED_RVA: 0x5d8e030
        public IReadOnlyCollection<string> BlackboardKeys
        {
            get
            {
                List<string> keys = new List<string>(_blackboard.Variables.Count);
                foreach (BlackboardVariable variable in _blackboard.Variables)
                {
                    keys.Add(variable.Key);
                }

                return keys;
            }
        }

        // PORTED_RVA: 0x5d8e260
        public ProducerContext(
            IEntityContext entityContext,
            IProducerClock clock = default,
            GameEventsManager gameEventsManager = default)
        {
            EntityContext = entityContext;
            Entity = entityContext?.Player;
            GameEventsManager = gameEventsManager;
            IArguments parentArguments = entityContext?.Arguments;
            Arguments = parentArguments != null
                ? (IArguments)new LayeredArguments(parentArguments)
                : new Arguments();
            Arguments.Set(ProducerContextKey, this);
            Clock = clock ?? new SystemTimeProducerClock();
            BlackboardLinks = new ProducerBlackboardLinks(_blackboard);
        }

        // PORTED_RVA: 0x5d8e5f8
        public void AttachScope(ProducerScope scope)
        {
            if (scope != null && Scope == null)
            {
                Scope = scope;
            }
        }

        // PORTED_RVA: 0x67a0b78
        public T Get<T>(string key, T defaultValue = default)
        {
            if (typeof(T).IsValueType && _blackboard.TryGetValue(key, out T value))
            {
                return value;
            }

            if (_blackboard.TryGetBoxed(key, out object boxed) && boxed != null)
            {
                return BlackboardConversion.Convert(key, boxed, defaultValue);
            }

            return defaultValue;
        }

        // PORTED_RVA: 0x67a16d8
        public bool TryGetValue<T>(string key, out T value)
        {
            return _blackboard.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x5d8e610
        public bool TryGetNumericValue(string key, out NumericValue value)
        {
            return NumericValue.TryReadBlackboard(_blackboard, key, out value);
        }

        // PORTED_RVA: 0x67a1180
        public void Set<T>(string key, T value)
        {
            BlackboardVariable previous = _blackboard.GetVariable(key);
            _blackboard.SetValue(key, value);
            NotifyStructureChanged(key, previous);
        }

        // PORTED_RVA: 0x5d8e61c
        public void Set(string key, object value)
        {
            SetDeclaredTyped(key, value);
        }

        // PORTED_RVA: 0x67a1588
        public void SetIfNotExists<T>(string key, T value)
        {
            if (_blackboard.Has(key))
            {
                return;
            }

            BlackboardVariable previous = _blackboard.GetVariable(key);
            _blackboard.SetValue(key, value);
            NotifyStructureChanged(key, previous);
        }

        // PORTED_RVA: 0x5d8e680
        public void SetIfNotExists(string key, object value)
        {
            if (_blackboard.Has(key))
            {
                return;
            }

            SetDeclaredTyped(key, value);
        }

        // PORTED_RVA: 0x5d8e620
        private void SetDeclaredTyped(string key, object value)
        {
            BlackboardVariable previous = _blackboard.GetVariable(key);
            ProducerBlackboardWriter.SetDeclaredTyped(_blackboard, key, value);
            NotifyStructureChanged(key, previous);
        }

        // PORTED_RVA: 0x5d8e6d0
        private void NotifyStructureChanged(string key, BlackboardVariable previous)
        {
            if (_blackboard.GetVariable(key) != previous)
            {
                BlackboardStructureChanged?.Invoke(key);
            }
        }

        // PORTED_RVA: 0x5d8e730
        public BlackboardVariable GetVariable(string key)
        {
            return _blackboard.GetVariable(key);
        }

        // PORTED_RVA: 0x5d8e748
        public void ShareVariable(BlackboardVariable variable)
        {
            if (variable == null)
            {
                _blackboard.Share(null);
                return;
            }

            BlackboardVariable previous = _blackboard.GetVariable(variable.Key);
            _blackboard.Share(variable);
            NotifyStructureChanged(variable.Key, previous);
        }

        // PORTED_RVA: 0x5d8e7b8
        public bool ContainsKey(string key)
        {
            return _blackboard.Has(key);
        }

        // PORTED_RVA: 0x5d8e7d0
        public void Remove(string key)
        {
            BlackboardVariable previous = _blackboard.GetVariable(key);
            _blackboard.Remove(key);
            NotifyStructureChanged(key, previous);
        }

        // PORTED_RVA: 0x5d8e828
        public bool TryGetRawValue(string key, out object value)
        {
            return _blackboard.TryGetBoxed(key, out value);
        }

        // PORTED_RVA: 0x5d8e840
        public (object, Type) GetRawValue(string key)
        {
            if (_blackboard.TryGetBoxed(key, out object value))
            {
                return (value, value?.GetType());
            }

            return (null, null);
        }
    }
}
