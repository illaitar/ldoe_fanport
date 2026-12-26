// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerInputBinding
namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerInputBinding
    {
        // PORTED_RVA: 0x44cf274
        public string JsonKey { get; }

        // PORTED_RVA: 0x44cf27c
        public ProducerInputTarget Target { get; }

        // PORTED_RVA: 0x44cf284
        public ProducerInputSource Source { get; }

        // PORTED_RVA: 0x44cf28c
        public string BlackboardGuid { get; }

        // PORTED_RVA: 0x44cf294
        // PORTED_RVA: 0x44cf29c
        public string BlackboardKey { get; private set; }

        // PORTED_RVA: 0x44cf2a4
        public string SourceNodeId { get; }

        // PORTED_RVA: 0x44cf2ac
        public string SourcePort { get; }

        // PORTED_RVA: 0x44cf2b4
        public string ValueType { get; }

        // PORTED_RVA: 0x44cf2bc
        private ProducerInputBinding(ProducerInputTarget target, ProducerInputSource source, string blackboardGuid, string blackboardKey, string sourceNodeId, string sourcePort, string valueType)
        {
            Target = target ?? ProducerInputTarget.Create(string.Empty);
            JsonKey = Target.Path;
            Source = source;
            BlackboardGuid = blackboardGuid;
            BlackboardKey = blackboardKey;
            SourceNodeId = sourceNodeId;
            SourcePort = GetOutputPortOrDefault(sourcePort);
            ValueType = valueType;
        }

        // PORTED_RVA: 0x44cf4c8
        public static ProducerInputBinding Blackboard(ProducerInputTarget target, string guid, string key, string valueType = default)
        {
            return new ProducerInputBinding(target, ProducerInputSource.Blackboard, guid, key, null, null, valueType);
        }

        // PORTED_RVA: 0x44cf55c
        public static ProducerInputBinding NodeOutput(ProducerInputTarget target, string sourceNodeId, string sourcePort = default, string valueType = default)
        {
            return new ProducerInputBinding(target, ProducerInputSource.NodeOutput, null, null, sourceNodeId, sourcePort, valueType);
        }

        // PORTED_RVA: 0x44cf5f0
        public void ResolveBlackboardKey(string key)
        {
            if (Source == ProducerInputSource.Blackboard)
            {
                BlackboardKey = key;
            }
        }

        // PORTED_RVA: 0x44cf470
        private static string GetOutputPortOrDefault(string port)
        {
            return string.IsNullOrEmpty(port) ? "result" : port;
        }
    }
}
