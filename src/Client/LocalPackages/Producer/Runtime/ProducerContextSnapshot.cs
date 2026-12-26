// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerContextSnapshot
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Kefir.Blackboard;
using UnityEngine;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerContextSnapshot : IBlackboardValues
    {
        private readonly IReadOnlyDictionary<string, object> _values;
        private readonly IReadOnlyCollection<string> _blackboardKeys;

        // PORTED_RVA: 0x5d94c3c
        public IReadOnlyCollection<string> BlackboardKeys => _blackboardKeys;

        // PORTED_RVA: 0x5d94c44
        public IReadOnlyCollection<string> Keys => _blackboardKeys;

        // PORTED_RVA: 0x5d94c4c
        public IReadOnlyDictionary<string, object> Values => _values;

        // PORTED_RVA: 0x5d94c54
        private ProducerContextSnapshot(IProducerContext context)
        {
            IReadOnlyCollection<string> keys = context?.BlackboardKeys;
            Dictionary<string, object> values = new Dictionary<string, object>(keys?.Count ?? 0);
            if (keys is IReadOnlyList<string> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Capture(context, list[i], values);
                }
            }
            else if (keys != null)
            {
                foreach (string key in keys)
                {
                    Capture(context, key, values);
                }
            }

            _values = new ReadOnlyDictionary<string, object>(values);
            _blackboardKeys = new ReadOnlyCollection<string>(new List<string>(values.Keys));
        }

        // PORTED_RVA: 0x5d95278
        private static void Capture(IProducerContext context, string key, Dictionary<string, object> values)
        {
            if (context.TryGetRawValue(key, out object value))
            {
                values[key] = CaptureValue(value);
            }
        }

        // PORTED_RVA: 0x5d94504
        internal static object CaptureValue(object value)
        {
            if (value is IReadOnlyList<Bounds> boundsList)
            {
                return new ReadOnlyCollection<Bounds>(new List<Bounds>(boundsList));
            }

            if (value is IReadOnlyDictionary<string, object> dict)
            {
                Dictionary<string, object> copy = new Dictionary<string, object>(dict.Count);
                foreach (KeyValuePair<string, object> pair in dict)
                {
                    copy[pair.Key] = CaptureValue(pair.Value);
                }

                return new ReadOnlyDictionary<string, object>(copy);
            }

            return value;
        }

        // PORTED_RVA: 0x5d949c4
        internal static ProducerContextSnapshot Capture(IProducerContext context)
        {
            return new ProducerContextSnapshot(context);
        }

        // PORTED_RVA: 0x67a199c
        public T Get<T>(string key, T defaultValue = default)
        {
            if (_values.TryGetValue(key, out object raw) && raw != null && BlackboardConversion.TryConvert(raw, out T converted))
            {
                return converted;
            }

            return defaultValue;
        }

        // PORTED_RVA: 0x5d95370
        public bool ContainsKey(string key)
        {
            return _values.ContainsKey(key);
        }

        // PORTED_RVA: 0x5d95418
        public bool TryGetRawValue(string key, out object value)
        {
            return _values.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x5d954d4
        public bool TryGetBoxed(string key, out object value)
        {
            return _values.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x5d95590
        public (object, Type) GetRawValue(string key)
        {
            if (_values.TryGetValue(key, out object value))
            {
                return (value, value?.GetType());
            }

            return (null, null);
        }
    }
}
