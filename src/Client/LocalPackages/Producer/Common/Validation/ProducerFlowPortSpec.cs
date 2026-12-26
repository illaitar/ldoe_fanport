// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerFlowPortSpec
namespace LocalPackages.Producer.Common.Validation
{
    public readonly struct ProducerFlowPortSpec
    {
        // PORTED_RVA: 0x5f1ae7c
        public string Key { get; }

        // PORTED_RVA: 0x5f1ae84
        public string DisplayName { get; }

        // PORTED_RVA: 0x5f1ae8c
        public bool IsRequired { get; }

        // PORTED_RVA: 0x5f1ae94
        public ProducerFlowPortSpec(string key, string displayName = default, bool isRequired = true)
        {
            Key = key ?? string.Empty;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? FormatDisplayName(Key) : displayName;
            IsRequired = isRequired;
        }

        // PORTED_RVA: 0x5f1af0c
        private static string FormatDisplayName(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            return char.ToUpperInvariant(key[0]).ToString() + key.Substring(1);
        }
    }
}
