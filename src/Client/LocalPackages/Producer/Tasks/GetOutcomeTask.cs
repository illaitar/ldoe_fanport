// PORTED_CLASS: LocalPackages.Producer.Tasks.GetOutcomeTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class GetOutcomeTask : ProducerValueTask<GetOutcomeTaskDescription>
    {
        // PORTED_RVA: 0x4799840
        public GetOutcomeTask(GetOutcomeTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47998a0
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            string formatted = FormatOutcome(RuntimeProducer?.Outcome);
            if (formatted == null)
            {
                return false;
            }

            if (port.Equals(FlowPort.Result))
            {
                value = RuntimeProducer?.Result;
                return true;
            }

            if (port.Equals(FlowPort.Outcome))
            {
                value = formatted;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x47999b4
        private static string FormatOutcome(ProducerOutcome? outcome)
        {
            if (!outcome.HasValue)
            {
                return null;
            }

            switch (outcome.Value)
            {
                case ProducerOutcome.Completed:
                    return "completed";
                case ProducerOutcome.Stopped:
                    return "stopped";
                default:
                    return null;
            }
        }
    }
}
