// PORTED_CLASS: LocalPackages.Producer.Tasks.OnDamagedTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnDamagedTask : ProducerEntityEventTask<OnDamagedTaskDescription>
    {
        // PORTED_RVA: 0x47a3ab8
        public OnDamagedTask(OnDamagedTaskDescription description, IProducerContext context)
            : base(description, context, ProducerEntityEventKind.Damaged)
        {
        }

        // PORTED_RVA: 0x47a3b58
        protected override void WriteEventOutputs(ProducerEntityEvent entityEvent)
        {
            Outputs.Set(Description.Id, OnDamagedTaskDescription.DamageOutputPort, entityEvent.Amount);
        }
    }
}
