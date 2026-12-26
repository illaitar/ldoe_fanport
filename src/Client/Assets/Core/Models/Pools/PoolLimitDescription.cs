// PORTED_CLASS: Assets.Core.Models.Pools.PoolLimitDescription
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Assets.Core.Models.Pools
{
    public sealed class PoolLimitDescription
    {
        private const string _idsKey = "ids";
        private const string _maxKey = "max";
        private static readonly List<PoolLimitDescription> _noLimits = new List<PoolLimitDescription>(0);

        // PORTED_RVA: 0x5c91178
        public IReadOnlyList<string> Ids { get; }

        // PORTED_RVA: 0x5c91180
        public int Count { get; }

        // PORTED_RVA: 0x5c91188
        public string Id => Ids.Count < 1 ? null : Ids[0];

        // PORTED_RVA: 0x5c912b8
        public PoolLimitDescription(string id, int count)
        {
            Ids = new[] { id };
            Count = count;
        }

        // PORTED_RVA: 0x5c9135c
        public PoolLimitDescription(IReadOnlyList<string> ids, int count)
        {
            Ids = ids ?? Array.Empty<string>();
            Count = count;
        }

        // PORTED_RVA: 0x5c91430
        public static List<PoolLimitDescription> CreateLimits(object rawLimits)
        {
            return CreateLimits(rawLimits, string.Empty, out _);
        }

        // PORTED_RVA: 0x5c914b0
        public static List<PoolLimitDescription> CreateLimits(object rawLimits, string ownerId, out List<string> issues)
        {
            issues = null;
            if (rawLimits is IDictionary<string, object> map)
            {
                return CreateFromMap(map, ownerId, ref issues);
            }
            if (rawLimits is IList<object> list)
            {
                return CreateFromList(list, ownerId, ref issues);
            }
            return _noLimits;
        }

        // PORTED_RVA: 0x5c915cc
        private static List<PoolLimitDescription> CreateFromMap(IDictionary<string, object> rawLimits, string ownerId, ref List<string> issues)
        {
            List<PoolLimitDescription> result = new List<PoolLimitDescription>(rawLimits.Count);
            foreach (string key in rawLimits.Keys)
            {
                if (!TryReadCount(rawLimits[key], out int count, out string problem))
                {
                    IgnoreLimit(ownerId, ref issues, "limit '" + key + "' " + problem + ", so the limit is dropped and the pool it names has no ceiling");
                    continue;
                }
                if (problem != null)
                {
                    IgnoreLimit(ownerId, ref issues, "limit '" + key + "' " + problem + ", and it is read as " + count);
                }
                result.Add(new PoolLimitDescription(key, count));
            }
            return result;
        }

        // PORTED_RVA: 0x5c91dc4
        private static List<PoolLimitDescription> CreateFromList(IList<object> rawLimits, string ownerId, ref List<string> issues)
        {
            List<PoolLimitDescription> result = new List<PoolLimitDescription>(rawLimits.Count);
            for (int i = 0; i < rawLimits.Count; i++)
            {
                if (!(rawLimits[i] is IDictionary<string, object> rawLimit))
                {
                    IgnoreLimit(ownerId, i, ref issues, "is not a node, so it is dropped and the pools it names have no ceiling");
                    continue;
                }
                if (!TryReadIds(rawLimit, out List<string> ids, out string idsProblem))
                {
                    IgnoreLimit(ownerId, i, ref issues, idsProblem + ", so it is dropped and the pools it would have named have no ceiling");
                    continue;
                }
                if (idsProblem != null)
                {
                    IgnoreLimit(ownerId, i, ref issues, idsProblem + ", and it is read as one pool id");
                }
                if (!rawLimit.TryGetValue(_maxKey, out object rawMax))
                {
                    IgnoreLimit(ownerId, i, ref issues, "names no 'max', so it is dropped — a missing ceiling would otherwise read as zero, which is never");
                    continue;
                }
                if (!TryReadCount(rawMax, out int max, out string maxProblem))
                {
                    IgnoreLimit(ownerId, i, ref issues, "has a 'max' that " + maxProblem + ", so it is dropped and the pools it names have no ceiling");
                    continue;
                }
                if (maxProblem != null)
                {
                    IgnoreLimit(ownerId, i, ref issues, "has a 'max' that " + maxProblem + ", and it is read as " + max);
                }
                result.Add(new PoolLimitDescription(ids, max));
            }
            return result;
        }

        // PORTED_RVA: 0x5c92318
        private static bool TryReadCount(object rawCount, out int count, out string problem)
        {
            count = 0;
            problem = null;
            if (rawCount == null)
            {
                problem = "has no value";
                return false;
            }
            if (rawCount is int intVal)
            {
                count = intVal;
                return true;
            }
            if (rawCount is long longVal)
            {
                if (longVal == (int)longVal)
                {
                    count = (int)longVal;
                    return true;
                }
                problem = "is " + longVal.ToString(CultureInfo.InvariantCulture) + ", which is out of range for a ceiling";
                return false;
            }
            if (rawCount is double doubleVal)
            {
                return TryReadFractional(doubleVal, out count, out problem);
            }
            if (rawCount is float floatVal)
            {
                return TryReadFractional(floatVal, out count, out problem);
            }
            if (rawCount is string textVal)
            {
                return TryReadText(textVal, out count, out problem);
            }
            problem = string.Format("is '{0}', which is not a number", rawCount);
            return false;
        }

        // PORTED_RVA: 0x5c92f4c
        private static bool TryReadText(string text, out int count, out string problem)
        {
            if (!double.TryParse(WithoutGroupSpaces(text), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double value))
            {
                count = 0;
                problem = "is '" + text + "', which is not a number";
                return false;
            }
            return TryReadFractional(value, out count, out problem);
        }

        // PORTED_RVA: 0x5c93090
        private static string WithoutGroupSpaces(string text)
        {
            if (text.IndexOf(' ') < 0 && text.IndexOf('\u00a0') < 0)
            {
                return text;
            }
            return text.Replace(" ", string.Empty).Replace("\u00a0", string.Empty);
        }

        // PORTED_RVA: 0x5c92dcc
        private static bool TryReadFractional(double fractional, out int count, out string problem)
        {
            double floored = Math.Floor(fractional);
            if (floored <= int.MaxValue && floored >= int.MinValue)
            {
                count = (int)floored;
                problem = floored == fractional
                    ? null
                    : "is " + fractional.ToString(CultureInfo.InvariantCulture) + ", which is not a whole number";
                return true;
            }
            count = 0;
            problem = "is " + fractional.ToString(CultureInfo.InvariantCulture) + ", which is out of range for a ceiling";
            return false;
        }

        // PORTED_RVA: 0x5c92778
        private static bool TryReadIds(IDictionary<string, object> rawLimit, out List<string> ids, out string problem)
        {
            ids = null;
            problem = null;
            if (!rawLimit.TryGetValue(_idsKey, out object rawIds))
            {
                problem = "names no 'ids'";
                return false;
            }
            if (rawIds is string singleId)
            {
                ids = new List<string>(1) { singleId };
                problem = "writes 'ids' as a plain string";
                return true;
            }
            if (!(rawIds is IDictionary<string, object>) && rawIds is IEnumerable enumerable)
            {
                ids = new List<string>(4);
                foreach (object item in enumerable)
                {
                    if (!(item is string id))
                    {
                        ids = null;
                        problem = "has an 'ids' entry that is not a pool id";
                        return false;
                    }
                    if (!string.IsNullOrEmpty(id))
                    {
                        ids.Add(id);
                    }
                }
                if (ids.Count > 0)
                {
                    return true;
                }
                problem = "has an empty 'ids'";
                return false;
            }
            problem = "has an 'ids' that is not a list";
            return false;
        }

        // PORTED_RVA: 0x5c926ac
        private static void IgnoreLimit(string ownerId, int index, ref List<string> issues, string reason)
        {
            IgnoreLimit(ownerId, ref issues, "limit number " + index + " " + reason);
        }

        // PORTED_RVA: 0x5c925a8
        private static void IgnoreLimit(string ownerId, ref List<string> issues, string reason)
        {
            if (issues == null)
            {
                issues = new List<string>(1);
            }
            issues.Add(reason);
        }
    }
}
