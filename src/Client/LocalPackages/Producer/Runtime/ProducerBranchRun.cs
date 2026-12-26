// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBranchRun
using System;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerBranchRun
    {
        // PORTED_RVA: 0x5d865e4
        public Producer Producer { get; }

        // PORTED_RVA: 0x5d865ec
        public ProducerTask Owner { get; }

        // PORTED_RVA: 0x5d865f4
        public FlowPort Port { get; }

        // PORTED_RVA: 0x5d865fc
        public ProducerObjectiveBinding ObjectiveBinding { get; }

        // PORTED_RVA: 0x5d86608
        public ProducerScope Scope { get; internal set; }

        // PORTED_RVA: 0x5d86618
        internal ProducerBranch Branch { get; }

        // PORTED_RVA: 0x5d86620
        internal ProducerBranchRun Watched { get; }

        // PORTED_RVA: 0x5d86628
        internal bool IsPulseChain { get; set; }

        // PORTED_RVA: 0x5d86638
        internal bool IsRootWatcher => Owner == null && !IsPulseChain;

        // PORTED_RVA: 0x5d86658
        internal int RootIndex { get; set; } = -1;

        // PORTED_RVA: 0x5d86668
        internal bool IsFlow { get; set; }

        // PORTED_RVA: 0x5d86678
        internal bool TookFlow { get; set; }

        // PORTED_RVA: 0x5d86688
        public bool IsRunning { get; internal set; } = true;

        // PORTED_RVA: 0x5d86698
        internal Action<ProducerBranchRun> Drained { get; set; }

        // PORTED_RVA: 0x5d86520
        internal ProducerBranchRun(
            Producer producer,
            ProducerTask owner,
            FlowPort port,
            ProducerBranch branch,
            ProducerObjectiveBinding objectiveBinding,
            ProducerBranchRun watched)
        {
            Producer = producer;
            Owner = owner;
            Port = port;
            Branch = branch;
            ObjectiveBinding = objectiveBinding;
            Watched = watched;
        }

        // PORTED_RVA: 0x5d866a8
        public override string ToString()
        {
            string ownerId = Owner?.Description?.Id ?? "root";
            return string.Format("{0}:{1}", ownerId, Port);
        }
    }
}
