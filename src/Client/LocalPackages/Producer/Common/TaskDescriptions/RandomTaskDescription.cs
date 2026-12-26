// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RandomTaskDescription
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
    [NodeCategory("Random")]
    [NodeDisplay("Random", "Случайное значение при активации потребителя", 0.4f, 0.7f, 0.9f, true, true, 1)]
    [NodeHint("Случайный {value_type} → Result")]
    [NodeSearchAliases("range", "chance", "probability", "dice", "рандом", "случайное", "шанс", "вероятность")]
    [ProducerType(typeof(IProducerTaskDescription), "random")]
    [ValueNode]
    public sealed class RandomTaskDescription : ProducerTaskDescription
    {
        [DefaultValue("float")]
        [FieldLabel("Type")]
        [FieldNoInput]
        [FieldOptions("float:Float", "int:Int", "bool:Chance (bool)")]
        public string valueType;

        [DefaultValue(0)]
        [FieldLabel("Min")]
        [ShowWhen("valueType", "float")]
        public ProducerInput<float> min;

        [DefaultValue(1)]
        [FieldLabel("Max")]
        [ShowWhen("valueType", "float")]
        public ProducerInput<float> max;

        [DefaultValue(0)]
        [FieldLabel("Min")]
        [ShowWhen("valueType", "int")]
        public ProducerInput<int> minInt;

        [DefaultValue(1)]
        [FieldLabel("Max")]
        [ShowWhen("valueType", "int")]
        public ProducerInput<int> maxInt;

        [DefaultValue(50)]
        [FieldLabel("Chance (%)")]
        [ShowWhen("valueType", "bool")]
        public ProducerInput<float> chance;

        [FieldExclude]
        [ValueOutput("Result", TypeField = "valueType")]
        public object result;

        // PORTED_RVA: 0x4615d0c
        public RandomTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            valueType = descrNode.GetString("value_type", "float");
            min = FloatInput(descrNode, "min", 0f);
            max = FloatInput(descrNode, "max", 1f);
            minInt = IntInput(descrNode, "min_int", 0);
            maxInt = IntInput(descrNode, "max_int", 1);
            chance = FloatInput(descrNode, "chance", 50f);
        }

        // PORTED_RVA: 0x4615f28
        // PORTED_RVA: 0x461677c
        public override IEnumerable<ProducerInputBinding> GetActiveInputBindings()
        {
            foreach (ProducerInputBinding binding in GetInputBindings())
            {
                string rootKey = binding.Target.Root;
                if ((valueType == "float" && (rootKey == "min" || rootKey == "max"))
                    || (valueType == "int" && (rootKey == "min_int" || rootKey == "max_int"))
                    || (valueType == "bool" && rootKey == "chance"))
                {
                    yield return binding;
                }
            }
        }

        // PORTED_RVA: 0x4615fdc
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (valueType == "float")
            {
                ValidateFinite(context, "min", min.FallbackValue, "random-range-finite");
                ValidateFinite(context, "max", max.FallbackValue, "random-range-finite");
                ValidateRangeOrder(context, "min", "max", min.FallbackValue > max.FallbackValue);
                return;
            }

            if (valueType == "int")
            {
                ValidateRangeOrder(context, "min_int", "max_int", minInt.FallbackValue > maxInt.FallbackValue);
                return;
            }

            if (valueType == "bool")
            {
                ValidateChance(context);
                return;
            }

            context.ErrorAt("random-value-type", "value_type", "Random поддерживает только Float, Int и Chance (bool)");
        }

        // PORTED_RVA: 0x4616588
        private void ValidateChance(IProducerNodeValidationContext context)
        {
            if (context.HasRootInputBinding("chance"))
            {
                return;
            }

            float value = chance.FallbackValue;
            if (ValidateFinite(context, "chance", value, "random-chance-finite") && (value < 0f || value > 100f))
            {
                context.WarningAt("random-chance-range", "chance", "Шанс будет ограничен диапазоном от 0 до 100 процентов");
            }
        }

        // PORTED_RVA: 0x4616258
        private static bool ValidateFinite(IProducerNodeValidationContext context, string key, float value, string rule)
        {
            if (!context.HasRootInputBinding(key) && (float.IsNaN(value) || float.IsInfinity(value)))
            {
                context.ErrorAt(rule, key, "Значение должно быть конечным числом");
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x46163bc
        private static void ValidateRangeOrder(IProducerNodeValidationContext context, string minKey, string maxKey, bool reversed)
        {
            if (reversed && !context.HasRootInputBinding(minKey) && !context.HasRootInputBinding(maxKey))
            {
                context.WarningAt("random-range-order", maxKey, "Min больше Max: границы будут переставлены местами");
            }
        }
    }
}
