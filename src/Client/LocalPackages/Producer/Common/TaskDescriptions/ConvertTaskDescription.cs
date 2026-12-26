// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ConvertTaskDescription
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Convert", "Приводит значение к другому числовому типу", 0.4f, 0.7f, 0.9f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "convert")]
    [ValueNode]
    public class ConvertTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e2d60
        private static readonly string[] TypeChoices = new[] { "int", "float", "double", "long" };

        [DefaultValue("int")]
        [FieldLabel("To")]
        [FieldNoInput]
        [FieldOptions("int:Int", "float:Float", "double:Double", "long:Long")]
        public string targetType;

        [FieldLabel("Rounding")]
        [ShowWhen("targetType", "int", "long")]
        public ConvertRounding rounding;

        [DynamicType(Choices = new[] { "float", "int", "double", "long" })]
        [FieldLabel("Value")]
        public ProducerInput<object> value;

        [FieldExclude]
        public string valueType;

        [FieldExclude]
        [ValueOutput("Result", TypeField = "targetType")]
        public object result;

        // PORTED_RVA: 0x44e2744
        public ConvertTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            targetType = descrNode.GetString("target_type", "int");
            rounding = ParseEnumField(descrNode, "rounding", "round", ConvertRounding.Round);
            valueType = descrNode.GetString("value_type", "float");
            value = Input("value", ParseValue(descrNode));
        }

        // PORTED_RVA: 0x44e2a8c
        public override bool TryGetDeclaredInputValueType(string rootJsonKey, out Type inputType)
        {
            inputType = null;
            if (rootJsonKey != "value")
            {
                return false;
            }

            return ProducerNodeSchema.TryGetSerializedValueType(valueType, out inputType);
        }

        // PORTED_RVA: 0x44e2b48
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Array.IndexOf(TypeChoices, targetType) < 0)
            {
                context.ErrorAt("convert-target-type", "target_type", "Convert поддерживает только Int, Float, Double и Long");
                return;
            }

            if (Array.IndexOf(TypeChoices, valueType) < 0)
            {
                context.ErrorAt("convert-value-type", "value_type", "Входное значение Convert должно быть Int, Float, Double или Long");
            }
        }

        // PORTED_RVA: 0x44e2914
        private object ParseValue(IDictionary<string, object> descrNode)
        {
            if (valueType == "int")
            {
                return ParseIntField(descrNode, "value", 0);
            }

            if (valueType == "long")
            {
                return ParseLongField(descrNode, "value", 0L);
            }

            if (valueType == "double")
            {
                return ParseDoubleField(descrNode, "value", 0d);
            }

            return ParseFloatField(descrNode, "value", 0f);
        }
    }
}
