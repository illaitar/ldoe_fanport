// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ClaimFlowTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Producer)]
    [ProducerType(typeof(IProducerTaskDescription), "claim_flow")]
    public class ClaimFlowTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "claim_flow";
        public const string OutcomePriorityKey = "outcome_priority";

        [FieldLabel("Outcome Priority")]
        public int OutcomePriority;

        // PORTED_RVA: 0x44e26b0
        public ClaimFlowTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            OutcomePriority = ParseIntField(descrNode, "outcome_priority", 0);
        }
    }
}
