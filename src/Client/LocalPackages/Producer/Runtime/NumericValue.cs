// PORTED_CLASS: LocalPackages.Producer.Runtime.NumericValue
using System;
using Kefir.Blackboard;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct NumericValue
    {
        private static class Reader<T>
        {
            public static readonly NumericValueKind Kind;
            public static readonly Func<NumericValue, T> Read;

            // PORTED_RVA: 0x7a38e48
            static Reader()
            {
                if (typeof(T) == typeof(int))
                {
                    Kind = NumericValueKind.Int;
                    Read = (Func<NumericValue, T>)(object)(Func<NumericValue, int>)(value => (int)value.AsLong());
                }
                else if (typeof(T) == typeof(long))
                {
                    Kind = NumericValueKind.Long;
                    Read = (Func<NumericValue, T>)(object)(Func<NumericValue, long>)(value => value.AsLong());
                }
                else if (typeof(T) == typeof(float))
                {
                    Kind = NumericValueKind.Float;
                    Read = (Func<NumericValue, T>)(object)(Func<NumericValue, float>)(value => (float)value.AsDouble());
                }
                else if (typeof(T) == typeof(double))
                {
                    Kind = NumericValueKind.Double;
                    Read = (Func<NumericValue, T>)(object)(Func<NumericValue, double>)(value => value.AsDouble());
                }
            }
        }

        private readonly long _integral;
        private readonly double _real;

        // PORTED_RVA: 0x5c2f560
        public NumericValueKind Kind { get; }

        // PORTED_RVA: 0x5c2f568
        public bool IsIntegral => Kind == NumericValueKind.Int || Kind == NumericValueKind.Long;

        // PORTED_RVA: 0x5c2f57c
        public bool IsValid => Kind != NumericValueKind.None;

        // PORTED_RVA: 0x5c2f58c
        public NumericValue(int value)
        {
            _integral = value;
            _real = 0d;
            Kind = NumericValueKind.Int;
        }

        // PORTED_RVA: 0x5c2f5a0
        public NumericValue(long value)
        {
            _integral = value;
            _real = 0d;
            Kind = NumericValueKind.Long;
        }

        // PORTED_RVA: 0x5c2f5b0
        public NumericValue(float value)
        {
            _integral = 0L;
            _real = value;
            Kind = NumericValueKind.Float;
        }

        // PORTED_RVA: 0x5c2f5c8
        public NumericValue(double value)
        {
            _integral = 0L;
            _real = value;
            Kind = NumericValueKind.Double;
        }

        // PORTED_RVA: 0x5c2f5dc
        public long AsLong()
        {
            return IsIntegral ? _integral : (long)_real;
        }

        // PORTED_RVA: 0x5c2f614
        public double AsDouble()
        {
            return IsIntegral ? _integral : _real;
        }

        // PORTED_RVA: 0x5c2f638
        public object Box(ref ProducerValueBox box)
        {
            switch (Kind)
            {
                case NumericValueKind.Int:
                    return box.Box((int)_integral);
                case NumericValueKind.Long:
                    return box.Box(_integral);
                case NumericValueKind.Float:
                    return box.Box((float)_real);
                case NumericValueKind.Double:
                    return box.Box(_real);
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x5c2f74c
        public static bool TryFromObject(object source, out NumericValue value)
        {
            if (source is int i)
            {
                value = new NumericValue(i);
                return true;
            }

            if (source is long l)
            {
                value = new NumericValue(l);
                return true;
            }

            if (source is float f)
            {
                value = new NumericValue(f);
                return true;
            }

            if (source is double d)
            {
                value = new NumericValue(d);
                return true;
            }

            value = default;
            return false;
        }

        // PORTED_RVA: 0x5c2f81c
        public static bool TryReadBlackboard(Blackboard blackboard, string key, out NumericValue value)
        {
            value = default;
            if (blackboard.TryGetValue(key, out int i))
            {
                value = new NumericValue(i);
                return true;
            }

            if (blackboard.TryGetValue(key, out long l))
            {
                value = new NumericValue(l);
                return true;
            }

            if (blackboard.TryGetValue(key, out float f))
            {
                value = new NumericValue(f);
                return true;
            }

            if (blackboard.TryGetValue(key, out double d))
            {
                value = new NumericValue(d);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x6752e64
        public bool TryGet<T>(out T value)
        {
            value = default;
            if (Reader<T>.Read == null)
                return false;

            if (Kind == Reader<T>.Kind || (Kind == NumericValueKind.Int && Reader<T>.Kind == NumericValueKind.Float))
            {
                value = Reader<T>.Read(this);
                return true;
            }

            return false;
        }
    }
}
