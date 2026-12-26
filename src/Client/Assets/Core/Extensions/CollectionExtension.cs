// PORTED_CLASS: Assets.Core.Extensions.CollectionExtension
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Client.Models.Randoms;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Core.Extensions
{
    public static class CollectionExtension
    {
        public static class EmptyList<T>
        {
            public static readonly IReadOnlyList<T> Instance;

            // PORTED_RVA: 0x867d248
            static EmptyList()
            {
                Instance = new List<T>(0);
            }
        }

        public static class EmptyHashSet<T>
        {
            public static readonly IReadOnlyCollection<T> Instance;

            // PORTED_RVA: 0x8603344
            static EmptyHashSet()
            {
                Instance = new HashSet<T>(0);
            }
        }

        // PORTED_RVA: 0x65d32d4
        public static IEnumerable<T> GetRandomElements<T>(this IEnumerable<T> elements, int count = 2147483647, IRandomModel randomModel = null)
        {
            using (elements.ToListFromPool(out List<T> currentElements))
            {
                int iterations = Math.Min(currentElements.Count, count);
                while (iterations-- > 0)
                {
                    int randomIndex = GetRange(randomModel, 0, currentElements.Count);
                    yield return currentElements[randomIndex];
                    currentElements.RemoveAt(randomIndex);
                }
            }
        }

        // PORTED_RVA: 0x5b5c424
        private static int GetRange(IRandomModel randomModel, int min, int max)
        {
            if (randomModel == null)
            {
                return UnityEngine.Random.Range(min, max);
            }

            return randomModel.FromRange(min, max, true);
        }

        // PORTED_RVA: 0x65d3440
        public static IEnumerable<T> GetRandomElementsByWeight<T>(this IEnumerable<IWeighted> elements, IEntityContext context, int count = 2147483647, IRandomModel randomModel = null)
        {
            double sum = 0.0;
            using (elements.Select(element =>
            {
                double weight = element.Weight.Generate(context.Player, context.Arguments);
                sum += weight;
                return (element, weight);
            }).ToListFromPool(out List<(IWeighted element, double weight)> cachedWeightedElements))
            {
                int iterations = Math.Min(cachedWeightedElements.Count, count);
                while (iterations-- > 0 && cachedWeightedElements.Count > 0)
                {
                    (int index, IWeighted element, double weight) randomElement = cachedWeightedElements.GetRandomElement(sum, randomModel);
                    yield return (T)randomElement.element;
                    cachedWeightedElements.RemoveAt(randomElement.index);
                    sum -= randomElement.weight;
                }
            }
        }

        // PORTED_RVA: 0x65d2f70
        [CanBeNull]
        private static (int, T, double) GetRandomElement<T>(this IList<(T, double)> elements, double totalWeight, IRandomModel randomModel = null) where T : class
        {
            (double currentWeight, double targetWeight) = (0.0, GetValue01(randomModel) * totalWeight);
            for (int i = 0; i < elements.Count; i++)
            {
                (T element, double weight) = elements[i];
                currentWeight += weight;
                if (currentWeight >= targetWeight)
                {
                    return (i, element, weight);
                }
            }

            (T lastElement, double lastWeight) = elements[elements.Count - 1];
            return (elements.Count - 1, lastElement, lastWeight);
        }

        // PORTED_RVA: 0x5b5c4f8
        private static double GetValue01(IRandomModel randomModel)
        {
            if (randomModel == null)
            {
                return UnityEngine.Random.value;
            }

            return randomModel.GetValue01();
        }

        // PORTED_RVA: 0x65d5208
        public static T Random<T>(this IList<T> list)
        {
            if (list.Count == 0)
            {
                throw new IndexOutOfRangeException("List needs at least one entry to call Random()");
            }

            if (list.Count == 1)
            {
                return list[0];
            }

            return list[UnityEngine.Random.Range(0, list.Count)];
        }

        // PORTED_RVA: 0x65d5820
        public static T RandomOrDefault<T>(this IList<T> list)
        {
            return list.Count == 0 ? default : list.Random();
        }

        // PORTED_RVA: 0x65d2890
        public static TValue GetFirst<TValue>(this ICollection<TValue> collection)
        {
            IEnumerator enumerator = collection.GetEnumerator();
            enumerator.Reset();
            enumerator.MoveNext();
            return (TValue)enumerator.Current;
        }

        // PORTED_RVA: 0x65d465c
        public static void Merge<TKey, TValue>(this IDictionary<TKey, TValue> collection, IDictionary<TKey, TValue> merge)
        {
            foreach (KeyValuePair<TKey, TValue> pair in merge)
            {
                collection[pair.Key] = pair.Value;
            }
        }

        // PORTED_RVA: 0x5b5c5a8
        public static void Clear(this byte[] collection)
        {
            for (int i = 0; i < collection.Length; i++)
            {
                collection[i] = 0;
            }
        }

        // PORTED_RVA: 0x65d1a88
        public static bool ContainsAny<TValue>(this ICollection<TValue> collection, IEnumerable<TValue> otherCollection)
        {
            return otherCollection.Any(collection.Contains);
        }

        // PORTED_RVA: 0x65d1d70
        public static bool ContainsAny<TValue>(this ICollection<TValue> collection, Func<TValue, bool> predicate, out TValue value)
        {
            value = collection.FirstOrDefault(predicate);
            return value != null;
        }

        // PORTED_RVA: 0x65d3538
        public static TValue GetValue<TValue>(this object[] collection, int index)
        {
            return (TValue)collection[index];
        }

        // PORTED_RVA: 0x65d7394
        public static TValue TryGetValue<TValue>(this object[] collection, int index)
        {
            return index < collection.Length ? (TValue)collection[index] : default;
        }

        // PORTED_RVA: 0x65d6b30
        public static Vector3 ToVector3<TValue>(this ICollection<TValue> collection)
        {
            Vector3 result = Vector3.zero;
            int index = 0;
            foreach (TValue item in collection)
            {
                if (index == 0)
                {
                    result.x = Convert.ToSingle(item);
                }
                else if (index == 1)
                {
                    result.y = Convert.ToSingle(item);
                }
                else if (index == 2)
                {
                    result.z = Convert.ToSingle(item);
                    break;
                }

                index++;
            }

            return result;
        }

        // PORTED_RVA: 0x65d0af0
        public static bool Contains<T>(this ICollection<T> collection, Predicate<T> match)
        {
            foreach (T item in collection)
            {
                if (match(item))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x65d3f60
        public static int IndexOfEnumerable<T>(this IEnumerable<T> enumerable, Predicate<T> match, int defaultIndex = -1)
        {
            int index = 0;
            foreach (T item in enumerable)
            {
                if (match(item))
                {
                    return index;
                }

                index++;
            }

            return defaultIndex;
        }

        // PORTED_RVA: 0x65d3768
        public static int IndexOf<T>(this IList<T> list, Predicate<T> match, int defaultIndex = -1)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (match(list[i]))
                {
                    return i;
                }
            }

            return defaultIndex;
        }

        // PORTED_RVA: 0x65d4ea0
        public static T PopLast<T>(this IList<T> list)
        {
            if (list.Count == 0)
            {
                throw new InvalidOperationException();
            }

            T result = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
            return result;
        }

        // PORTED_RVA: 0x65cf1e8
        public static bool Add<T>(this ICollection<T> collection, IEnumerable<T> addedCollection)
        {
            int count = collection.Count;
            foreach (T item in addedCollection)
            {
                collection.Add(item);
            }

            return collection.Count > count;
        }

        // PORTED_RVA: 0x65d1efc
        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            foreach (T item in collection)
            {
                action(item);
            }
        }

        // PORTED_RVA: 0x65d0380
        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                collection.Add(item);
            }
        }

        // PORTED_RVA: 0x65d6754
        public static void Sort<T>(this T[] array, Comparison<T> comparison)
        {
            Array.Sort(array, comparison);
        }

        // PORTED_RVA: 0x65d6830
        public static PooledObject<List<T>> ToListFromPool<T>(this IEnumerable<T> collection, out List<T> list)
        {
            PooledObject<List<T>> pooled = ListPool<T>.Get(out list);
            list.AddRange(collection);
            return pooled;
        }

        // PORTED_RVA: 0x65d6798
        public static PooledObject<HashSet<T>> ToHashSetFromPool<T>(this IEnumerable<T> collection, out HashSet<T> hashSet)
        {
            PooledObject<HashSet<T>> pooled = HashSetPool<T>.Get(out hashSet);
            hashSet.AddRange(collection);
            return pooled;
        }

        // PORTED_RVA: 0x65d5fa0
        public static void Shuffle<T>(this IList<T> list, System.Random random)
        {
            int n = list.Count;
            while (n > 1)
            {
                int k = random.Next(0, n);
                n--;
                (list[k], list[n]) = (list[n], list[k]);
            }
        }

        // PORTED_RVA: 0x65d59b0
        public static void RemoveWithShuffle<T>(this IList<T> list, int index)
        {
            list[index] = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
        }
    }
}
