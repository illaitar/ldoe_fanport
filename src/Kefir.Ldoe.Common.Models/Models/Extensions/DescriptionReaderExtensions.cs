// PORTED_CLASS: Models.Extensions.DescriptionReaderExtensions
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.DescriptionReader;

namespace Models.Extensions
{
    public static class DescriptionReaderExtensions
    {
        // PORTED_RVA: 0x6610ff4
        public static IReadOnlyCollection<T> BuildArrayConcreteType<TInterface, T>(this IDescriptionReader reader)
            where TInterface : class
            where T : class, TInterface
        {
            Framework.Legacy.Core.Collection.IReadOnlyCollection<TInterface> items = reader.BuildArray<TInterface>();
            List<T> result = new List<T>();
            foreach (TInterface item in items)
            {
                result.Add((T)item);
            }
            return result;
        }

        // PORTED_RVA: 0x661140c
        public static Dictionary<string, T> BuildDictionary<T>(this IDescriptionReader reader, Func<IDescriptionReader, T> func)
        {
            Dictionary<string, T> result = new Dictionary<string, T>(reader.Keys.Count());
            foreach (string key in reader.Keys)
            {
                result.Add(key, func(reader.GetNode(key)));
            }
            return result;
        }

        // PORTED_RVA: 0x6611dfc
        public static List<T> BuildList<T>(this IDescriptionReader reader, Func<IDescriptionReader, T> func)
        {
            List<T> result = new List<T>(reader.Keys.Count());
            foreach (string key in reader.Keys)
            {
                result.Add(func(reader.GetNode(key)));
            }
            return result;
        }
    }
}
