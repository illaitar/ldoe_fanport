// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.WaitForLocationTriggerTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("События")]
    [NodeDisplay("Wait For Location Trigger", "Ждёт, пока триггер LocationModel включится или совпадёт с нужным значением", 0.4f, 0.7f, 0.3f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "wait_for_location_trigger")]
    public class WaitForLocationTriggerTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x462364c
        [FieldLabel("Trigger Id")]
        public ProducerInput<string> TriggerId { get; }

        // PORTED_RVA: 0x4623658
        [BoolDropdown]
        [FieldLabel("Expected Value")]
        public ProducerInput<bool> ExpectedValue { get; }

        // PORTED_RVA: 0x4623664
        public WaitForLocationTriggerTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            TriggerId = StringInput(descrNode, "trigger_id", string.Empty);
            ExpectedValue = BoolInput(descrNode, "expected_value", true);
        }

        // PORTED_RVA: 0x4623764
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TriggerId.FallbackValue) && !context.HasRootInputBinding("trigger_id"))
            {
                context.ErrorAt("location-trigger-id", "trigger_id", "Wait For Location Trigger нужен Trigger Id");
            }
        }
    }
}
