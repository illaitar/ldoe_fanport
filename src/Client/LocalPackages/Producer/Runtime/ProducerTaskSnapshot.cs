// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerTaskSnapshot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerTaskSnapshot
    {
        public readonly string Id;
        public readonly string Type;
        public readonly ProducerTaskState State;
        public readonly int ArrivalCount;

        // PORTED_RVA: 0x5d956bc
        private ProducerTaskSnapshot(string id, string type, ProducerTaskState state, int arrivalCount)
        {
            Id = id;
            Type = type;
            State = state;
            ArrivalCount = arrivalCount;
        }

        // PORTED_RVA: 0x5d94a1c
        internal static ProducerTaskSnapshot Capture(ProducerTask task)
        {
            if (task == null)
                return new ProducerTaskSnapshot(null, null, ProducerTaskState.Failed, 0);

            return new ProducerTaskSnapshot(task.Description?.Id, task.Description?.Type, task.TaskState, task.ArrivalCount);
        }
    }
}
