// PORTED_CLASS: LocalPackages.Producer.Tasks.ClaimFlowTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class ClaimFlowTask : ProducerTask<ClaimFlowTaskDescription>
    {
        // PORTED_RVA: 0x47930a0
        public override bool IsInstant => false;

        // PORTED_RVA: 0x47930a8
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x47930b0
        internal int Priority => Description.OutcomePriority;

        // PORTED_RVA: 0x4793040
        public ClaimFlowTask(ClaimFlowTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4793108
        protected override void OnStart()
        {
            RuntimeProducer?.ClaimOutcome(this);
        }

        // PORTED_RVA: 0x4793120
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x4793128
        internal void GrantOutcome()
        {
            Complete();
        }

        // PORTED_RVA: 0x4793130
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? "Ждёт решения исхода" : null;
        }
    }
}
