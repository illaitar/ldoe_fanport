// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerFailure

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerFailure
    {
        public readonly string Code;
        public readonly string Stage;
        public readonly string NodeId;
        public readonly string Message;
        public readonly string ExceptionText;

        // PORTED_RVA: 0x5d93e9c
        public bool IsEmpty => string.IsNullOrEmpty(Code) && string.IsNullOrEmpty(Message) && string.IsNullOrEmpty(ExceptionText);

        // PORTED_RVA: 0x5d9212c
        public ProducerFailure(string code, string stage, string nodeId, string message, string exceptionText = null)
        {
            Code = code;
            Stage = stage;
            NodeId = nodeId;
            Message = message;
            ExceptionText = exceptionText;
        }

        // PORTED_RVA: 0x5d93ee0
        public override string ToString()
        {
            string stage = string.IsNullOrEmpty(NodeId) ? Stage : Stage + "/" + NodeId;
            string details = string.IsNullOrEmpty(ExceptionText) ? Message : Message + ": " + ExceptionText;
            return "[" + Code + "] " + stage + ": " + details;
        }
    }
}
