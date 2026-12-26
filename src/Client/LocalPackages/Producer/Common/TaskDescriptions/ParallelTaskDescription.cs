// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ParallelTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "parallel")]
    public class ParallelTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44ee99c
        public int OutputCount { get; }

        // PORTED_RVA: 0x44ee9a4
        public ParallelTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            OutputCount = IntInput(descrNode, "outputs", 1).FallbackValue;
        }

        // PORTED_RVA: 0x44eea44
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (OutputCount <= 0)
            {
                context.ErrorAt("parallel-output-count", "outputs", "У Parallel должен быть объявлен хотя бы один выход");
            }
        }

        // PORTED_RVA: 0x44eeb60
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            List<ProducerFlowPortSpec> specs = new List<ProducerFlowPortSpec>();
            for (int i = 0; i < OutputCount; i++)
            {
                specs.Add(new ProducerFlowPortSpec(i.ToString(), i.ToString(), false));
            }

            return specs;
        }
    }
}
