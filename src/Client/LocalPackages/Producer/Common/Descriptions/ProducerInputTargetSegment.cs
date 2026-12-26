// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerInputTargetSegment
namespace LocalPackages.Producer.Common.Descriptions
{
    public readonly struct ProducerInputTargetSegment
    {
        public readonly string Key;
        public readonly int Index;
        public readonly bool IsIndex;

        // PORTED_RVA: 0x44d00f0
        private ProducerInputTargetSegment(string key, int index, bool isIndex)
        {
            Key = key;
            Index = index;
            IsIndex = isIndex;
        }

        // PORTED_RVA: 0x44cfdd8
        public static ProducerInputTargetSegment ForKey(string key)
        {
            return new ProducerInputTargetSegment(key, -1, false);
        }

        // PORTED_RVA: 0x44cffa8
        public static ProducerInputTargetSegment ForIndex(int index)
        {
            return new ProducerInputTargetSegment(null, index, true);
        }
    }
}
