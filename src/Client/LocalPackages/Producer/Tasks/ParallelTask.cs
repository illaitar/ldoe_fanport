// PORTED_CLASS: LocalPackages.Producer.Tasks.ParallelTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class ParallelTask : ProducerTask<ParallelTaskDescription>
    {
        // PORTED_RVA: 0x47a6ae4
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47a6a84
        public ParallelTask(ParallelTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47a6aec
        protected override void OnStart()
        {
            CompleteAll();
        }
    }
}
