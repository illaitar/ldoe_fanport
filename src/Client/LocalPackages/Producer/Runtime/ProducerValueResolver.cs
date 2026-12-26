// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerValueResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerValueResolver
    {
        private readonly ProducerTask _task;

        // PORTED_RVA: 0x5f11940
        public ProducerValueResolver(ProducerTask task)
        {
            _task = task;
        }

        // PORTED_RVA: 0x67a3c18
        public T Read<T>(string jsonKey, T fallbackValue)
        {
            return Read(jsonKey, fallbackValue, false);
        }

        // PORTED_RVA: 0x67a4858
        internal T ReadInput<T>(string jsonKey, T fallbackValue)
        {
            return Read(jsonKey, fallbackValue, true);
        }

        // PORTED_RVA: 0x67a3e40
        private T Read<T>(string jsonKey, T fallbackValue, bool fallbackWhenBindingFails)
        {
            if (!TryGetBinding(jsonKey, out ProducerInputBinding binding))
                return fallbackValue;

            if (ProducerNumeric.IsNumeric(typeof(T))
                && TryResolveNumeric(binding, out NumericValue numericValue)
                && numericValue.TryGet(out T numericResult))
                return numericResult;

            if (TryReadTyped(binding, out T typedResult))
                return typedResult;

            if (TryResolve(binding, out object raw))
                return BlackboardConversion.Convert(jsonKey, raw, fallbackWhenBindingFails ? fallbackValue : default);

            return fallbackWhenBindingFails ? fallbackValue : default;
        }

        // PORTED_RVA: 0x5f11948
        public bool HasResolvedValue(string jsonKey)
        {
            if (!TryGetBinding(jsonKey, out ProducerInputBinding binding))
                return false;

            if (TryResolveNumeric(binding, out _))
                return true;

            return TryResolve(binding, out _);
        }

        // PORTED_RVA: 0x5f11f74
        public bool TryReadNumeric(string jsonKey, NumericValue fallback, out NumericValue value)
        {
            value = fallback;
            if (TryGetBinding(jsonKey, out ProducerInputBinding binding))
            {
                if (TryResolveNumeric(binding, out value))
                    return true;

                if (TryResolve(binding, out object raw))
                    return NumericValue.TryFromObject(raw, out value);

                value = fallback;
            }

            return fallback.IsValid;
        }

        // PORTED_RVA: 0x5f11a2c
        private bool TryResolveNumeric(ProducerInputBinding binding, out NumericValue value)
        {
            value = default;
            if (binding.Source == ProducerInputSource.NodeOutput)
                return _task.TryResolveNumericNodeOutput(binding.SourceNodeId, new FlowPort(binding.SourcePort), out value);

            string key = binding.BlackboardKey;
            if (string.IsNullOrEmpty(key))
                return false;

            if (_task.Context is IProducerNumericContext numericContext)
                return numericContext.TryGetNumericValue(key, out value);

            if (_task.Context.TryGetValue(key, out int intVal))
                value = new NumericValue(intVal);
            else if (_task.Context.TryGetValue(key, out long longVal))
                value = new NumericValue(longVal);
            else if (_task.Context.TryGetValue(key, out float floatVal))
                value = new NumericValue(floatVal);
            else if (_task.Context.TryGetValue(key, out double doubleVal))
                value = new NumericValue(doubleVal);

            return value.IsValid;
        }

        // PORTED_RVA: 0x5f119b0
        private bool TryGetBinding(string jsonKey, out ProducerInputBinding binding)
        {
            binding = null;
            if (_task == null || !_task.HasInputBindings)
                return false;

            binding = _task.InputDescription.GetInputBinding(jsonKey);
            return binding != null;
        }

        // PORTED_RVA: 0x67a4b2c
        private bool TryReadTyped<T>(ProducerInputBinding binding, out T value)
        {
            value = default;
            if (binding.Source != ProducerInputSource.Blackboard)
                return false;

            string key = binding.BlackboardKey;
            if (string.IsNullOrEmpty(key))
                return false;

            return _task.Context.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x5f11e30
        private bool TryResolve(ProducerInputBinding binding, out object value)
        {
            value = null;
            if (binding.Source == ProducerInputSource.NodeOutput)
                return _task.TryResolveNodeOutput(binding.SourceNodeId, new FlowPort(binding.SourcePort), out value);

            string key = binding.BlackboardKey;
            if (string.IsNullOrEmpty(key))
                return false;

            return _task.Context.TryGetRawValue(key, out value);
        }
    }
}
