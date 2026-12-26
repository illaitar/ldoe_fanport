// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerInput`1

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerInput<T>
    {
        // PORTED_RVA: 0x7741b04
        public string JsonKey { get; }

        // PORTED_RVA: 0x7741b0c
        public T FallbackValue { get; }

        // PORTED_RVA: 0x7741b14
        public ProducerInput(string jsonKey, T fallbackValue)
        {
            JsonKey = jsonKey;
            FallbackValue = fallbackValue;
        }

        // PORTED_RVA: 0x7741b3c
        public T Read(ProducerValueResolver resolver)
        {
            return resolver.ReadInput(JsonKey, FallbackValue);
        }

        // PORTED_RVA: 0x7741bc8
        public bool HasResolvedValue(ProducerValueResolver resolver)
        {
            return resolver.HasResolvedValue(JsonKey);
        }
    }
}
