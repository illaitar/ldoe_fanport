// PORTED_CLASS: LocalPackages.Producer.Tasks.CalculatorTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class CalculatorTask : ProducerNumericValueTask<CalculatorTaskDescription>
    {
        // PORTED_RVA: 0x47928c4
        public CalculatorTask(CalculatorTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4792924
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            NumericValue.TryFromObject(Description.a.FallbackValue, out NumericValue fallbackA);
            NumericValue.TryFromObject(Description.b.FallbackValue, out NumericValue fallbackB);
            if (!Values.TryReadNumeric("a", fallbackA, out NumericValue a) ||
                !Values.TryReadNumeric("b", fallbackB, out NumericValue b))
            {
                return false;
            }

            string valueType = Description.valueType;
            if ((valueType == CalculatorTaskDescription.IntType || valueType == CalculatorTaskDescription.LongType) &&
                (!a.IsIntegral || !b.IsIntegral))
            {
                double result = ApplyReal(a.AsDouble(), b.AsDouble());
                value = valueType == CalculatorTaskDescription.IntType
                    ? new NumericValue((int)result)
                    : new NumericValue((long)result);
                return true;
            }

            if (valueType == CalculatorTaskDescription.IntType)
            {
                value = new NumericValue((int)ApplyIntegral(a.AsLong(), b.AsLong()));
            }
            else if (valueType == CalculatorTaskDescription.LongType)
            {
                value = new NumericValue(ApplyIntegral(a.AsLong(), b.AsLong()));
            }
            else if (valueType == CalculatorTaskDescription.DoubleType)
            {
                value = new NumericValue(ApplyReal(a.AsDouble(), b.AsDouble()));
            }
            else
            {
                value = new NumericValue((float)ApplyReal(a.AsDouble(), b.AsDouble()));
            }

            return true;
        }

        // PORTED_RVA: 0x4792db0
        private double ApplyReal(double a, double b)
        {
            switch (Description.operation)
            {
                case CalculatorOperation.Add:
                    return a + b;
                case CalculatorOperation.Subtract:
                    return a - b;
                case CalculatorOperation.Multiply:
                    return a * b;
                case CalculatorOperation.Divide:
                    return b != 0.0 ? a / b : 0.0;
                default:
                    return 0.0;
            }
        }

        // PORTED_RVA: 0x4792e64
        private long ApplyIntegral(long a, long b)
        {
            switch (Description.operation)
            {
                case CalculatorOperation.Add:
                    return a + b;
                case CalculatorOperation.Subtract:
                    return a - b;
                case CalculatorOperation.Multiply:
                    return a * b;
                case CalculatorOperation.Divide:
                    return b != 0L ? a / b : 0L;
                default:
                    return 0L;
            }
        }
    }
}
