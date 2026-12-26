// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerNodeParseDiagnostic
namespace LocalPackages.Producer.Common.Validation
{
    public readonly struct ProducerNodeParseDiagnostic
    {
        // PORTED_RVA: 0x5f1ae3c
        public string FieldPath { get; }

        // PORTED_RVA: 0x5f1ae44
        public string Message { get; }

        // PORTED_RVA: 0x5f1ae4c
        public ProducerNodeParseDiagnostic(string fieldPath, string message)
        {
            FieldPath = fieldPath;
            Message = message;
        }
    }
}
