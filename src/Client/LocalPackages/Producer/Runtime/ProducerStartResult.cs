// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerStartResult
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerStartResult
    {
        public readonly ProducerHandle Handle;
        public readonly ProducerOutcomeEvent? SynchronousOutcome;
        public readonly ProducerFailure? Rejection;

        // PORTED_RVA: 0x5f0e1d4
        public bool HasHandle => Handle.IsValid;

        // PORTED_RVA: 0x5f0e1dc
        public bool CompletedSynchronously => SynchronousOutcome.HasValue;

        // PORTED_RVA: 0x5f0e218
        public ProducerFailure? Failure => SynchronousOutcome.HasValue ? SynchronousOutcome.Value.Failure : Rejection;

        // PORTED_RVA: 0x5f0e2ac
        internal ProducerStartResult(ProducerHandle handle, ProducerOutcomeEvent? synchronousOutcome, ProducerFailure? rejection = null)
        {
            Handle = handle;
            SynchronousOutcome = synchronousOutcome;
            Rejection = rejection;
        }
    }
}
