// PORTED_CLASS: LocalPackages.Producer.Runtime.FlowEdge

namespace LocalPackages.Producer.Runtime
{
    public readonly struct FlowEdge
    {
        // PORTED_RVA: 0x5c2f1b8
        public string SourceId { get; }

        // PORTED_RVA: 0x5c2f1c0
        public FlowPort Port { get; }

        // PORTED_RVA: 0x5c2f1c8
        public string TargetId { get; }

        // PORTED_RVA: 0x5c2f1d0
        public FlowEdge(string sourceId, FlowPort port, string targetId)
        {
            SourceId = sourceId;
            Port = port;
            TargetId = targetId;
        }
    }
}
