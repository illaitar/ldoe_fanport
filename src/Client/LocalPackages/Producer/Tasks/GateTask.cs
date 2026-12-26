// PORTED_CLASS: LocalPackages.Producer.Tasks.GateTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class GateTask : ProducerTask<GateTaskDescription>
    {
        // PORTED_RVA: 0x47969d0
        public GateTask(GateTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4796a30
        protected override void OnStart()
        {
            IsConditionMet();
            _ = LogsTrace;
        }

        // PORTED_RVA: 0x4796a8c
        private bool IsConditionMet()
        {
            return GateTaskDescription.ValuesMatch(Description.value.Read(Values), Description.expectedValue.Read(Values));
        }

        // PORTED_RVA: 0x4796b5c
        protected override bool CanComplete()
        {
            return IsConditionMet();
        }
    }
}
