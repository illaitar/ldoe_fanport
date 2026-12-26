// PORTED_CLASS: LocalPackages.Producer.Tasks.EndTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class EndTask : ProducerTask<EndTaskDescription>
    {
        // PORTED_RVA: 0x4794bb8
        public override bool IsInstant => true;

        // PORTED_RVA: 0x4794bc0
        internal override bool IsGraphSink => true;

        // PORTED_RVA: 0x4794b58
        public EndTask(EndTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4794bc8
        protected override void OnStart()
        {
            EndBranch();
        }
    }
}
