// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerValueOutputSpec
using System;

namespace LocalPackages.Producer.Common.Validation
{
    public readonly struct ProducerValueOutputSpec
    {
        // PORTED_RVA: 0x5f1afc4
        public string Key { get; }

        // PORTED_RVA: 0x5f1afcc
        public string DisplayName { get; }

        // PORTED_RVA: 0x5f1afd4
        public Type ValueType { get; }

        // PORTED_RVA: 0x5f1afdc
        public string TypeField { get; }

        // PORTED_RVA: 0x5f1afe4
        public ProducerValueOutputSpec(string key, string displayName, Type valueType, string typeField = default)
        {
            Key = key ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            ValueType = valueType ?? typeof(object);
            TypeField = typeField;
        }

        // PORTED_RVA: 0x5f1b0a8
        public Type ResolveValueType(string typeName)
        {
            if (!string.IsNullOrEmpty(TypeField) && ProducerNodeSchema.TryGetSerializedValueType(typeName, out Type resolved))
            {
                return resolved;
            }

            return ValueType;
        }
    }
}
