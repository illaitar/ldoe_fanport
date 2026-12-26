// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.BranchTaskDescription`1
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public abstract class BranchTaskDescription<T> : ProducerTaskDescription
    {
        [FlowOutput(null, false)]
        public const string TruePort = "true";

        [FlowOutput(null, false)]
        public const string FalsePort = "false";

        // PORTED_RVA: 0x80d7e28
        public static readonly FlowPort TrueFlowPort = new FlowPort("true");
        public static readonly FlowPort FalseFlowPort = new FlowPort("false");

        [DynamicType]
        [FieldLabel("Value")]
        public ProducerInput<T> value;

        [FieldLabel("Operator")]
        [HideOptionsWhen("value_type", new[] { "string", "bool" }, new[] { "greater_than", "less_than", "greater_or_equal", "less_or_equal" })]
        public BranchOperator @operator;

        [DynamicType(LinkedTo = "value")]
        [FieldLabel("Compare")]
        [HideWhen("operator", "exists", "not_exists")]
        public ProducerInput<T> compareValue;

        // PORTED_RVA: 0x80d7984
        protected BranchTaskDescription(IDictionary<string, object> descrNode, Func<IDictionary<string, object>, string, T> parseValue) : base(descrNode)
        {
            value = ParsedInput(descrNode, "value", parseValue);
            @operator = ParseEnumField(descrNode, "operator", "equals", BranchOperator.Equals);
            compareValue = ParsedInput(descrNode, "compare_value", parseValue);
        }

        // PORTED_RVA: 0x80d7b00
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (typeof(T) == typeof(bool)
                && @operator != BranchOperator.Equals
                && @operator != BranchOperator.NotEquals
                && @operator != BranchOperator.Exists
                && @operator != BranchOperator.NotExists)
            {
                context.ErrorAt("branch-operator", "operator", string.Format("If (Branch) по bool не поддерживает оператор '{0}'", @operator));
            }

            if ((@operator == BranchOperator.Exists || @operator == BranchOperator.NotExists)
                && !context.HasRootInputBinding("value"))
            {
                context.ErrorAt("branch-exists-binding", "value", string.Format("Для If (Branch) с оператором {0} поле Value должно быть привязано к рантайм-источнику", @operator));
            }
        }
    }
}
