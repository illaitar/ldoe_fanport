// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutcomeEvent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerOutcomeEvent
    {
        public readonly ProducerHandle Handle;
        public readonly string DescriptionId;
        public readonly ProducerOutcome Outcome;
        public readonly object Result;
        public readonly ProducerFailure? Failure;
        public readonly ProducerFinalSnapshot Snapshot;

        // PORTED_RVA: 0x5f08010
        public ProducerOutcomeEvent(ProducerHandle handle, string descriptionId, ProducerOutcome outcome, object result, Producer instance)
            : this(handle, descriptionId, outcome, result, instance != null ? instance.Failure : null, ProducerFinalSnapshot.Capture(instance, handle))
        {
        }

        // PORTED_RVA: 0x5f080a8
        internal ProducerOutcomeEvent(ProducerHandle handle, string descriptionId, ProducerOutcome outcome, object result, ProducerFailure? failure, ProducerFinalSnapshot snapshot)
        {
            Handle = handle;
            DescriptionId = descriptionId;
            Outcome = outcome;
            Result = snapshot?.Result ?? result;
            Failure = failure;
            Snapshot = snapshot;
        }
    }
}
