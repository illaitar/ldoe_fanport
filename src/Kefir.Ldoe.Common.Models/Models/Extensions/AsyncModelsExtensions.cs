// PORTED_CLASS: Models.Extensions.AsyncModelsExtensions
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Awaiter;

namespace Models.Extensions
{
    public static class AsyncModelsExtensions
    {
        // PORTED_RVA: 0x64f8928
        public static async IAwaiter<T[]> WhenAll<T>(this IEnumerable<IAwaiter<T>> awaiters)
        {
            T[] result = new T[awaiters.Count()];
            int index = 0;
            foreach (IAwaiter<T> awaiter in awaiters)
            {
                await awaiter;
                result[index++] = awaiter.GetResult();
            }
            return result;
        }
    }
}
