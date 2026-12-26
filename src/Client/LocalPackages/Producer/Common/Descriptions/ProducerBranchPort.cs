// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerBranchPort
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.Descriptions
{
    public readonly struct ProducerBranchPort
    {
        // PORTED_RVA: 0x5f21420
        public FlowPort Port { get; }

        // PORTED_RVA: 0x5f21428
        public ProducerBranchKind Kind { get; }

        // PORTED_RVA: 0x5f21430
        public ProducerBranchMode Mode { get; }

        // PORTED_RVA: 0x5f21438
        public string Label { get; }

        // PORTED_RVA: 0x5f21440
        public bool Repeats => Mode == ProducerBranchMode.Repeat;

        // PORTED_RVA: 0x5f21450
        public bool IsFlow => Mode == ProducerBranchMode.Flow;

        // PORTED_RVA: 0x5f213d8
        public ProducerBranchPort(FlowPort port, ProducerBranchKind kind, ProducerBranchMode mode, string label)
        {
            Port = port;
            Kind = kind;
            Mode = mode;
            Label = label;
        }
    }
}
