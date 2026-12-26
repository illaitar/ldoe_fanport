// PORTED_CLASS: LdoeClient.Utils.Extensions
using System;
using System.Collections.Generic;

namespace LdoeClient.Utils
{
    public static class Extensions
    {
        // PORTED_RVA: 0x66c45ac
        public static TSource MinByCustom<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            return source.GetBytComparePredicateCustom(keySelector, result => result < 0);
        }

        // PORTED_RVA: 0x66c426c
        public static TSource MaxByCustom<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            return source.GetBytComparePredicateCustom(keySelector, result => result >= 0);
        }

        // PORTED_RVA: 0x66c34f8
        private static TSource GetBytComparePredicateCustom<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<int, bool> ifPredicate)
        {
            if (source == null)
            {
                throw new ArgumentNullException("source");
            }

            if (keySelector == null)
            {
                throw new ArgumentNullException("keySelector");
            }

            using (IEnumerator<TSource> enumerator = source.GetEnumerator())
            {
                if (!enumerator.MoveNext())
                {
                    return default(TSource);
                }

                TSource best = enumerator.Current;
                TKey bestKey = keySelector(best);
                Comparer<TKey> comparer = Comparer<TKey>.Default;

                while (enumerator.MoveNext())
                {
                    TSource candidate = enumerator.Current;
                    TKey candidateKey = keySelector(candidate);
                    if (ifPredicate(comparer.Compare(candidateKey, bestKey)))
                    {
                        best = candidate;
                        bestKey = candidateKey;
                    }
                }

                return best;
            }
        }
    }
}
