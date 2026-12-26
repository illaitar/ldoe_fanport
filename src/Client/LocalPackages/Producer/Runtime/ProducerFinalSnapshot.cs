// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerFinalSnapshot
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerFinalSnapshot
    {
        // PORTED_RVA: 0x5d940b4
        public ProducerHandle Handle { get; }

        // PORTED_RVA: 0x5d940bc
        public string DescriptionId { get; }

        // PORTED_RVA: 0x5d940c4
        public string OwnerUid { get; }

        // PORTED_RVA: 0x5d940cc
        public ProducerState State { get; }

        // PORTED_RVA: 0x5d940d4
        public object Result { get; }

        // PORTED_RVA: 0x5d940dc
        public ProducerContextSnapshot Context { get; }

        // PORTED_RVA: 0x5d940e4
        public ProducerOutputSnapshot Outputs { get; }

        // PORTED_RVA: 0x5d940ec
        public IReadOnlyList<ProducerTaskSnapshot> Tasks { get; }

        // PORTED_RVA: 0x5d940f4
        private ProducerFinalSnapshot(Producer producer, ProducerHandle handle)
        {
            Handle = handle;
            DescriptionId = producer?.Id;
            OwnerUid = producer?.OwnerUid;
            State = producer != null ? producer.State : ProducerState.Failed;
            Result = ProducerContextSnapshot.CaptureValue(producer?.Result);
            Context = ProducerContextSnapshot.Capture(producer?.Context);
            Outputs = producer?.Outputs?.CreateSnapshot() ?? ProducerOutputSnapshot.Empty();

            IReadOnlyList<ProducerTask> tasks = producer?.Tasks;
            List<ProducerTaskSnapshot> snapshots = new List<ProducerTaskSnapshot>(tasks != null ? tasks.Count : 0);
            if (tasks != null)
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    snapshots.Add(ProducerTaskSnapshot.Capture(tasks[i]));
                }
            }

            Tasks = new ReadOnlyCollection<ProducerTaskSnapshot>(snapshots);
        }

        // PORTED_RVA: 0x5d94bd4
        internal static ProducerFinalSnapshot Capture(Producer producer, ProducerHandle handle)
        {
            return new ProducerFinalSnapshot(producer, handle);
        }
    }
}
