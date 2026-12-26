// PORTED_CLASS: Assets.Core.Models.ReferenceValidation.Containers.ReferencesValidatorContainer`1
using System.Collections.Generic;

namespace Assets.Core.Models.ReferenceValidation.Containers
{
    public class ReferencesValidatorContainer<T> where T : class
    {
        // PORTED_RVA: 0x7a40f24
        private static readonly List<T> _items = new List<T>();

        // PORTED_RVA: 0x7a40ccc
        public static void Clear()
        {
            _items.Clear();
        }

        // PORTED_RVA: 0x7a40d98
        public static void Add(T reward)
        {
            _items.Add(reward);
        }

        // PORTED_RVA: 0x7a40ea4
        public static IEnumerable<T> ForEach()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                yield return _items[i];
            }
        }

        // PORTED_RVA: 0x7a40f1c
        public ReferencesValidatorContainer()
        {
        }
    }
}
