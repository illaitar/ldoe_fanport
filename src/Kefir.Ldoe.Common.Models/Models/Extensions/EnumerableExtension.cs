// PORTED_CLASS: Models.Extensions.EnumerableExtension
using System;
using System.Collections.Generic;
using System.Linq;

namespace Models.Extensions
{
    public static class EnumerableExtension
    {
        // PORTED_RVA: 0x667dbd0
        public static void Apply<T>(this IEnumerable<T> enumerable)
        {
            foreach (T item in enumerable)
            {
            }
        }

        // PORTED_RVA: 0x667da44
        public static IEnumerable<T> ActionSelect<T>(this IEnumerable<T> enumerable, Action<T> action)
        {
            return enumerable.Select(enumerableItem =>
            {
                action(enumerableItem);
                return enumerableItem;
            });
        }
    }
}
