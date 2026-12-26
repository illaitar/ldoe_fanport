// PORTED_CLASS: LocalPackages.Producer.Tasks.RandomTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class RandomTask : ProducerNumericValueTask<RandomTaskDescription>
    {
        private ProducerValueBox _result;

        // PORTED_RVA: 0x47ab43c
        public RandomTask(RandomTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x47ab49c
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            if (Description.valueType == "bool")
            {
                return SampleBool(out value);
            }

            return base.TryEvaluateValue(port, out value);
        }

        // PORTED_RVA: 0x47ab700
        public override bool HasNumericOutput(FlowPort port)
        {
            return !string.Equals(Description.valueType, "bool");
        }

        // PORTED_RVA: 0x47ab774
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            string valueType = Description.valueType;
            if (valueType == "float")
            {
                return SampleFloat(out value);
            }

            if (valueType == "int")
            {
                value = new NumericValue(SampleInt());
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x47ab8cc
        private bool SampleFloat(out NumericValue value)
        {
            value = default;
            float a = Description.min.Read(Values);
            float b = Description.max.Read(Values);
            if (float.IsNaN(a) || float.IsInfinity(a) || float.IsNaN(b) || float.IsInfinity(b))
            {
                return false;
            }

            float min = a <= b ? a : b;
            float max = a <= b ? b : a;
            double t = min == max ? 0.0 : Random.value;
            value = new NumericValue((float)(t * max + (1.0 - t) * min));
            return true;
        }

        // PORTED_RVA: 0x47aba44
        private int SampleInt()
        {
            int a = Description.minInt.Read(Values);
            int b = Description.maxInt.Read(Values);
            int min = a <= b ? a : b;
            int max = a <= b ? b : a;
            if (min == max)
            {
                return min;
            }

            if (max != int.MaxValue)
            {
                return Random.Range(min, max + 1);
            }

            if (min == int.MinValue)
            {
                return (Random.Range(0, 0x10000) << 16) | Random.Range(0, 0x10000);
            }

            return Random.Range(min - 1, int.MaxValue) + 1;
        }

        // PORTED_RVA: 0x47ab5bc
        private bool SampleBool(out object value)
        {
            value = null;
            float chance = Description.chance.Read(Values);
            if (float.IsNaN(chance) || float.IsInfinity(chance))
            {
                return false;
            }

            bool rolled = chance >= 100f || (chance > 0f && Random.value < chance / 100f);
            value = _result.Box(rolled);
            return true;
        }
    }
}
