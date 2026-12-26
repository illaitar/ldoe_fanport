// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.CalculatorTaskDescription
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
    [NodeDisplay("Calculator", "Считает арифметику над двумя значениями", 0.4f, 0.7f, 0.9f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "calculator")]
    [ValueNode]
    public class CalculatorTaskDescription : ProducerTaskDescription
    {
        public const string FloatType = "float";
        public const string IntType = "int";
        public const string DoubleType = "double";
        public const string LongType = "long";

        [DefaultValue("float")]
        [FieldLabel("Output Type")]
        [FieldNoInput]
        [FieldOptions("float:Float", "int:Int", "double:Double", "long:Long")]
        public string valueType;

        [FieldLabel("Operation")]
        public CalculatorOperation operation;

        [DynamicType(NumericOnly = true, Choices = new[] { "float", "int", "double", "long" })]
        [FieldLabel("A")]
        public ProducerInput<object> a;

        [DynamicType(NumericOnly = true, Choices = new[] { "float", "int", "double", "long" })]
        [FieldLabel("B")]
        public ProducerInput<object> b;

        [FieldExclude]
        [ValueOutput("Result", TypeField = "valueType")]
        public object result;

        // PORTED_RVA: 0x44e1a80
        public CalculatorTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            valueType = descrNode.GetString("value_type", "float");
            operation = ParseEnumField(descrNode, "operation", "add", CalculatorOperation.Add);
            a = Input("a", ParseOperand(descrNode, "a"));
            b = Input("b", ParseOperand(descrNode, "b"));
        }

        // PORTED_RVA: 0x44e1d30
        public override bool TryGetDeclaredInputValueType(string rootJsonKey, out Type inputType)
        {
            inputType = null;
            if (rootJsonKey == "a" || rootJsonKey == "b")
            {
                inputType = typeof(NumericInputValue);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x44e1e20
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!ProducerNodeSchema.TryGetSerializedValueType(valueType, out Type resolvedType) || !IsSupported(resolvedType))
            {
                context.ErrorAt("calculator-value-type", "value_type", "Calculator поддерживает только Int, Float, Double и Long");
                return;
            }

            ValidateOperand(context, "a", a.FallbackValue);
            ValidateOperand(context, "b", b.FallbackValue);

            if (operation == CalculatorOperation.Divide && !context.HasRootInputBinding("b") && IsZero(b.FallbackValue))
            {
                context.WarningAt("calculator-divide-by-zero", "b", "Делитель B равен нулю: в рантайме результат будет 0");
            }
        }

        // PORTED_RVA: 0x44e2098
        private static bool IsSupported(Type type)
        {
            return type == typeof(int) || type == typeof(float) || type == typeof(double) || type == typeof(long);
        }

        // PORTED_RVA: 0x44e1c50
        private object ParseOperand(IDictionary<string, object> descrNode, string jsonKey)
        {
            return descrNode.TryGetValue(jsonKey, out object raw) ? raw : 0;
        }

        // PORTED_RVA: 0x44e2444
        private static bool IsZero(object value)
        {
            if (value == null)
            {
                return false;
            }

            if (value is int i)
            {
                return i == 0;
            }

            if (value is long l)
            {
                return l == 0L;
            }

            if (value is float f)
            {
                return f == 0f;
            }

            if (value is double d)
            {
                return d == 0d;
            }

            return false;
        }

        // PORTED_RVA: 0x44e2194
        private static void ValidateOperand(IProducerNodeValidationContext context, string key, object value)
        {
            if (context.HasRootInputBinding(key))
            {
                return;
            }

            if (!ProducerNumeric.IsNumeric(value?.GetType()))
            {
                context.ErrorAt("calculator-operand", key, "Операнд " + key.ToUpperInvariant() + " должен быть Int, Float, Double или Long");
                return;
            }

            if (value is float f)
            {
                if (!float.IsNaN(f) && !float.IsInfinity(f))
                {
                    return;
                }
            }
            else if (value is double d)
            {
                if (!double.IsNaN(d) && !double.IsInfinity(d))
                {
                    return;
                }
            }
            else
            {
                return;
            }

            context.ErrorAt("calculator-operand", key, "Операнд " + key.ToUpperInvariant() + " должен быть конечным числом");
        }
    }
}
