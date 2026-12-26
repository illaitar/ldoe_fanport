// PORTED_CLASS: LocalPackages.Producer.Tasks.OnKilledTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnKilledTask : ProducerEntityEventTask<OnKilledTaskDescription>
    {
        // PORTED_RVA: 0x47a60a4
        public OnKilledTask(OnKilledTaskDescription description, IProducerContext context)
            : base(description, context, ProducerEntityEventKind.Killed)
        {
        }
    }
}
