// PORTED_CLASS: LocalPackages.Producer.Tasks.RerouteTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RerouteTask : ProducerTask<RerouteTaskDescription>
    {
        // PORTED_RVA: 0x47acf08
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47acea8
        public RerouteTask(RerouteTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47acf10
        protected override void OnStart()
        {
        }
    }
}
