// PORTED_CLASS: Kefir.Blackboard.Serialization.IBlackboardSerializationPolicy
// PORTED_CLASS: Kefir.Blackboard.Serialization.BlackboardTypeRegistry
using System;
using System.Collections.Generic;

namespace Kefir.Blackboard.Serialization
{
    public interface IBlackboardSerializationPolicy
    {
        bool ShouldSerialize(string key);
    }

    public sealed class BlackboardTypeRegistry
    {
        public readonly struct Registration
        {
            public readonly string TypeKey;
            public readonly Type Type;
            public readonly Action<Blackboard, string, object, BlackboardScope> SetBoxedValue;

            // PORTED_RVA: 0x88a8048
            public Registration(
                string typeKey,
                Type type,
                Action<Blackboard, string, object, BlackboardScope> setBoxedValue)
            {
                TypeKey = typeKey;
                Type = type;
                SetBoxedValue = setBoxedValue;
            }
        }

        private readonly Dictionary<string, Registration> _byKey = new Dictionary<string, Registration>();
        private readonly Dictionary<Type, Registration> _byType = new Dictionary<Type, Registration>();

        // PORTED_RVA: 0x88a7f6c
        public BlackboardTypeRegistry()
        {
        }

        // PORTED_RVA: 0x65b80dc
        // PORTED_RVA: 0x65b7b3c
        public void Register<T>(string typeKey)
        {
            static void SetBoxedValue(Blackboard blackboard, string key, object value, BlackboardScope scope)
            {
                blackboard.SetValue(key, (T)value, scope);
            }

            Registration registration = new Registration(typeKey, typeof(T), SetBoxedValue);
            _byKey[typeKey] = registration;
            _byType[typeof(T)] = registration;
        }

        // PORTED_RVA: 0x88a7e0c
        public bool TryGetByType(Type type, out Registration registration)
        {
            return _byType.TryGetValue(type, out registration);
        }

        // PORTED_RVA: 0x88a7e74
        public bool TrySetBoxed(Type type, object value, string key, Blackboard target, BlackboardScope scope)
        {
            if (value == null || type == null)
            {
                return false;
            }

            if (!_byType.TryGetValue(type, out Registration registration))
            {
                return false;
            }

            registration.SetBoxedValue(target, key, value, scope);
            return true;
        }
    }
}
