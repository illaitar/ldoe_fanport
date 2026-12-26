// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerStartArgs
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerStartArgs
    {
        public readonly IReadOnlyDictionary<string, object> Overrides;
        public readonly string OwnerUid;
        public readonly ProducerObjectiveBinding ObjectiveBinding;
        public readonly IProducerContext SharedBlackboard;

        // PORTED_RVA: 0x5f0e104
        public bool IsEmpty => Overrides == null || Overrides.Count == 0;

        // PORTED_RVA: 0x5f0e1b4
        public bool HasOwner => !string.IsNullOrEmpty(OwnerUid);

        // PORTED_RVA: 0x5f0e078
        public ProducerStartArgs(IReadOnlyDictionary<string, object> overrides)
        {
            Overrides = overrides;
            OwnerUid = null;
            ObjectiveBinding = default;
            SharedBlackboard = null;
        }

        // PORTED_RVA: 0x5f0e08c
        public ProducerStartArgs(IReadOnlyDictionary<string, object> overrides, string ownerUid)
        {
            Overrides = overrides;
            OwnerUid = ownerUid;
            ObjectiveBinding = default;
            SharedBlackboard = null;
        }

        // PORTED_RVA: 0x5f0e09c
        public ProducerStartArgs(IReadOnlyDictionary<string, object> overrides, string ownerUid, ProducerObjectiveBinding objectiveBinding, IProducerContext sharedBlackboard = null)
        {
            Overrides = overrides;
            OwnerUid = ownerUid;
            ObjectiveBinding = objectiveBinding;
            SharedBlackboard = sharedBlackboard;
        }
    }
}
