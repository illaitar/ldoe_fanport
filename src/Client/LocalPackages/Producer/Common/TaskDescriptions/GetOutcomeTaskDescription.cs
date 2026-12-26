// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GetOutcomeTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("Get Outcome", "Отдаёт исход и результат завершения в value-порты", 0.42f, 0.36f, 0.55f, true, true, 2)]
    [NodeSearchAliases("outcome", "result", "get outcome", "ending", "getoutcome")]
    [ProducerType(typeof(IProducerTaskDescription), "get_outcome")]
    [ValueNode]
    public class GetOutcomeTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e5118
        [FieldExclude]
        [ValueOutput("Outcome")]
        public string Outcome => null;

        // PORTED_RVA: 0x44e5120
        [FieldExclude]
        [ValueOutput("Result")]
        public object Result => null;

        // PORTED_RVA: 0x44e5128
        public GetOutcomeTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
