// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationPathWalker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Models.Users.Migrations
{
    public static class MigrationPathWalker
    {
        // PORTED_RVA: 0x5fefa78
        public static bool Walk(IDictionary<string, object> root, MigrationPathSegment[] path, MigrationPathVisitor visitor, bool createMissing = false)
        {
            if (root == null || path == null || path.Length == 0)
            {
                return false;
            }
            return WalkInternal(root, path, 0, visitor, createMissing);
        }

        // PORTED_RVA: 0x5fefaa4
        private static bool WalkInternal(object node, MigrationPathSegment[] path, int pathIndex, MigrationPathVisitor visitor, bool createMissing)
        {
            if (node == null)
            {
                return false;
            }
            MigrationPathSegment segment = path[pathIndex];
            if (pathIndex == path.Length - 1)
            {
                if (node is IDictionary<string, object> dict)
                {
                    return visitor(dict, segment.RawKey);
                }
                return false;
            }
            switch (segment.Type)
            {
                case MigrationPathSegmentType.ForEach:
                    return ProcessForEach(node, path, pathIndex, visitor, createMissing);
                case MigrationPathSegmentType.Select:
                    return ProcessSelect(node, path, pathIndex, in segment, visitor, createMissing);
                case MigrationPathSegmentType.First:
                    return ProcessFirst(node, path, pathIndex, in segment, visitor, createMissing);
                case MigrationPathSegmentType.FirstAny:
                    return ProcessFirstAny(node, path, pathIndex, visitor, createMissing);
                default:
                    if (node is IDictionary<string, object> dict)
                    {
                        return ProcessKey(dict, path, pathIndex, in segment, visitor, createMissing);
                    }
                    return false;
            }
        }

        // PORTED_RVA: 0x5ff0b30
        private static bool ProcessKey(IDictionary<string, object> node, MigrationPathSegment[] path, int pathIndex, in MigrationPathSegment segment, MigrationPathVisitor visitor, bool createMissing)
        {
            if (node.TryGetValue(segment.RawKey, out object child))
            {
                return WalkInternal(child, path, pathIndex + 1, visitor, createMissing);
            }
            if (!createMissing)
            {
                return false;
            }
            Dictionary<string, object> newDict = new Dictionary<string, object>();
            bool result = WalkInternal(newDict, path, pathIndex + 1, visitor, true);
            node[segment.RawKey] = newDict;
            return result;
        }

        // PORTED_RVA: 0x5fefc9c
        private static bool ProcessForEach(object node, MigrationPathSegment[] path, int pathIndex, MigrationPathVisitor visitor, bool createMissing)
        {
            bool anyMatched = false;
            foreach (IDictionary<string, object> child in EnumerateDictChildren(node))
            {
                anyMatched |= WalkInternal(child, path, pathIndex + 1, visitor, createMissing);
            }
            return anyMatched;
        }

        // PORTED_RVA: 0x5feff84
        private static bool ProcessSelect(object node, MigrationPathSegment[] path, int pathIndex, in MigrationPathSegment segment, MigrationPathVisitor visitor, bool createMissing)
        {
            if (!segment.IsValidFilter)
            {
                return false;
            }
            bool anyMatched = false;
            foreach (IDictionary<string, object> child in EnumerateDictChildren(node))
            {
                if (child.TryGetValue(segment.FilterKey, out object value) &&
                    MigrationPathValueMatcher.IsMatch(value, in segment))
                {
                    anyMatched |= WalkInternal(child, path, pathIndex + 1, visitor, createMissing);
                }
            }
            return anyMatched;
        }

        // PORTED_RVA: 0x5ff0334
        private static bool ProcessFirst(object node, MigrationPathSegment[] path, int pathIndex, in MigrationPathSegment segment, MigrationPathVisitor visitor, bool createMissing)
        {
            if (!segment.IsValidFilter)
            {
                return false;
            }
            foreach (IDictionary<string, object> child in EnumerateDictChildren(node))
            {
                if (child.TryGetValue(segment.FilterKey, out object value) &&
                    MigrationPathValueMatcher.IsMatch(value, in segment))
                {
                    return WalkInternal(child, path, pathIndex + 1, visitor, createMissing);
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ff06ec
        private static bool ProcessFirstAny(object node, MigrationPathSegment[] path, int pathIndex, MigrationPathVisitor visitor, bool createMissing)
        {
            if (node is IDictionary<string, object> dict)
            {
                using (IEnumerator<KeyValuePair<string, object>> enumerator = dict.GetEnumerator())
                {
                    if (enumerator.MoveNext() && enumerator.Current.Value is IDictionary<string, object> childDict)
                    {
                        return WalkInternal(childDict, path, pathIndex + 1, visitor, createMissing);
                    }
                }
                return false;
            }
            if (node is IList<object> list && list.Count > 0 && list[0] is IDictionary<string, object> firstDict)
            {
                return WalkInternal(firstDict, path, pathIndex + 1, visitor, createMissing);
            }
            return false;
        }

        // PORTED_RVA: 0x5ff0d04
        private static IEnumerable<IDictionary<string, object>> EnumerateDictChildren(object node)
        {
            if (node is IDictionary<string, object> dict)
            {
                foreach (KeyValuePair<string, object> kvp in dict)
                {
                    if (kvp.Value is IDictionary<string, object> childDict)
                    {
                        yield return childDict;
                    }
                }
            }
            else if (node is IList<object> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] is IDictionary<string, object> childDict)
                    {
                        yield return childDict;
                    }
                }
            }
        }
    }
}
