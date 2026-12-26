// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RunSpawnerTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Спавн")]
    [NodeDisplay("Run Spawner", "Запускает спавнер «по запросу» на текущей локации", 0.2f, 0.7f, 0.5f, true, true, 1)]
    [NodeHint("Спавнер: {spawner_id}")]
    [ProducerType(typeof(IProducerTaskDescription), "run_spawner")]
    public class RunSpawnerTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x461bc9c
        [ContentDropdown("locations")]
        [FieldLabel(null)]
        public string Location { get; }

        // PORTED_RVA: 0x461bca4
        [FieldLabel(null)]
        public ProducerInput<string> SpawnerId { get; }

        // PORTED_RVA: 0x461bcb0
        [FieldLabel("Serialized")]
        public bool Serialized { get; }

        // PORTED_RVA: 0x461bcb8
        public RunSpawnerTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Location = descrNode.GetString("location", string.Empty);
            SpawnerId = StringInput(descrNode, "spawner_id", string.Empty);
            Serialized = ParseBoolField(descrNode, "serialized", false);
        }

        // PORTED_RVA: 0x461bdec
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(SpawnerId.FallbackValue) && !context.HasRootInputBinding("spawner_id"))
            {
                context.ErrorAt("spawner-id", "spawner_id", "Run Spawner нужен Spawner Id");
            }
        }
    }
}
