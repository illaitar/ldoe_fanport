// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AwaitTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "await")]
    public class AwaitTaskDescription : ProducerTaskDescription
    {
        [FieldLabel(null)]
        public AwaitMode Mode;

        [HideWhen("Mode", "any")]
        [OptionalGroup("Override expected count", "expected_count")]
        public int ExpectedCount;

        // PORTED_RVA: 0x44e0cdc
        [FieldExclude]
        public bool HasExplicitExpectedCount { get; }

        // PORTED_RVA: 0x44e0ce4
        public AwaitTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Mode = ParseEnumField(descrNode, "mode", "all", AwaitMode.All);
            HasExplicitExpectedCount = descrNode.ContainsKey("expected_count") && descrNode["expected_count"] != null;
            ExpectedCount = HasExplicitExpectedCount ? ParseIntField(descrNode, "expected_count", 2) : 2;
        }

        // PORTED_RVA: 0x44e0f04
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!HasExplicitExpectedCount)
            {
                return;
            }

            if (Mode == AwaitMode.Any)
            {
                context.WarningAt("await-expected-count", "expected_count", "Await Any не смотрит на expected_count");
            }
            else if (ExpectedCount <= 0)
            {
                context.ErrorAt("await-expected-count", "expected_count", "У Await All expected_count должен быть больше нуля");
            }
        }
    }
}
