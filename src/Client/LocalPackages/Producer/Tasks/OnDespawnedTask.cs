// PORTED_CLASS: LocalPackages.Producer.Tasks.OnDespawnedTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnDespawnedTask : ProducerEntityEventTask<OnDespawnedTaskDescription>
    {
        // PORTED_RVA: 0x47a3c38
        public OnDespawnedTask(OnDespawnedTaskDescription description, IProducerContext context)
            : base(description, context, ProducerEntityEventKind.Despawned)
        {
        }
    }
}
