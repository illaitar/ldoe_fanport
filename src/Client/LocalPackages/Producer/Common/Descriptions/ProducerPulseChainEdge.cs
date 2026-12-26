// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerPulseChainEdge
namespace LocalPackages.Producer.Common.Descriptions
{
    public readonly struct ProducerPulseChainEdge
    {
        // PORTED_RVA: 0x44d1de0
        public string SourceId { get; }

        // PORTED_RVA: 0x44d1de8
        public string Port { get; }

        // PORTED_RVA: 0x44d1df0
        public string TargetId { get; }

        // PORTED_RVA: 0x44d1df8
        public ProducerPulseChainEdge(string sourceId, string port, string targetId)
        {
            SourceId = sourceId;
            Port = port;
            TargetId = targetId;
        }
    }
}
