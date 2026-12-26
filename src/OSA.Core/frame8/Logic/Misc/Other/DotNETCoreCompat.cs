// PORTED_CLASS: frame8.Logic.Misc.Other.DotNETCoreCompat
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace frame8.Logic.Misc.Other
{
    public static class DotNETCoreCompat
    {
        // PORTED_RVA: 0x6619140
        public static List<TOut> ConvertAll<TIn, TOut>(IEnumerable<TIn> objects, Func<TIn, TOut> converter)
        {
            var result = new List<TOut>();
            foreach (var obj in objects)
                result.Add(converter(obj));
            return result;
        }

        // PORTED_RVA: 0x6619908
        public static TOut[] ConvertAllToArray<TIn, TOut>(IEnumerable<TIn> objects, Func<TIn, TOut> converter)
        {
            return ConvertAll(objects, converter).ToArray();
        }
    }
}
