// PORTED_CLASS: Extensions.ValueExtensions
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Extensions
{
    public static class ValueExtensions
    {
        // PORTED_RVA: 0x60af390
        public static object NormalizeToPrimitiveValue(this object item)
        {
            if (item is ICustomValue customValue)
            {
                return customValue.GetInsideData();
            }
            return item;
        }

        // PORTED_RVA: 0x690a130
        public static IEither<Unit, T> AsOptional<T>(this T value) where T : class
        {
            if (value == null)
            {
                return new Left<Unit, T>(Unit.unit);
            }
            return new Right<Unit, T>(value);
        }

        // PORTED_RVA: 0x690a1e4
        public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> kvp, out TKey key, out TValue value)
        {
            key = kvp.Key;
            value = kvp.Value;
        }

        // PORTED_RVA: 0x60b6754
        public static IEither<Unit, string> AsOptional(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new Left<Unit, string>(Unit.unit);
            }
            return new Right<Unit, string>(value);
        }
    }
}
