// PORTED_CLASS: LocalPackages.Producer.Tasks.ConvertTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class ConvertTask : ProducerNumericValueTask<ConvertTaskDescription>
    {
        // PORTED_RVA: 0x47937a8
        public ConvertTask(ConvertTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4793808
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            NumericValue.TryFromObject(Description.value.FallbackValue, out NumericValue fallback);
            if (!Values.TryReadNumeric("value", fallback, out NumericValue source))
            {
                object raw = Description.value.Read(Values);
                if (!ProducerNumeric.TryReadDouble(raw, out double parsed))
                {
                    return false;
                }

                source = new NumericValue(parsed);
            }

            string targetType = Description.targetType;
            if (targetType == CalculatorTaskDescription.IntType)
            {
                value = new NumericValue((int)ReadIntegral(source));
            }
            else if (targetType == CalculatorTaskDescription.LongType)
            {
                value = new NumericValue(ReadIntegral(source));
            }
            else if (targetType == CalculatorTaskDescription.DoubleType)
            {
                value = new NumericValue(source.AsDouble());
            }
            else
            {
                value = new NumericValue((float)source.AsDouble());
            }

            return true;
        }

        // PORTED_RVA: 0x4793af8
        private long ReadIntegral(NumericValue source)
        {
            if (source.IsIntegral)
            {
                return source.AsLong();
            }

            return (long)Round(source.AsDouble());
        }

        // PORTED_RVA: 0x4793b64
        private double Round(double value)
        {
            switch (Description.rounding)
            {
                case ConvertRounding.Floor:
                    return Math.Floor(value);
                case ConvertRounding.Ceil:
                    return Math.Ceiling(value);
                case ConvertRounding.Truncate:
                    return Math.Truncate(value);
                default:
                    return Math.Round(value, MidpointRounding.AwayFromZero);
            }
        }
    }
}
