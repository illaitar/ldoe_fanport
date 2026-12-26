// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerCheckpointRecord
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerCheckpointRecord
    {
        // PORTED_RVA: 0x5d896e0
        public string Checkpoint { get; }

        private readonly IDictionary<string, object> _blackboard;

        // PORTED_RVA: 0x5d896e8
        public IDictionary<string, object> Blackboard => (IDictionary<string, object>)ProducerCheckpointStore.CloneValue(_blackboard);

        // PORTED_RVA: 0x5d89b84
        public ProducerCheckpointRecord(string checkpoint, IDictionary<string, object> blackboard)
        {
            Checkpoint = checkpoint;
            _blackboard = (IDictionary<string, object>)ProducerCheckpointStore.CloneValue(blackboard);
        }

        // PORTED_RVA: 0x5d89c48
        internal bool SameAs(ProducerCheckpointRecord other)
        {
            return Checkpoint == other.Checkpoint && ProducerCheckpointStore.SameValue(_blackboard, other._blackboard);
        }
    }
}
