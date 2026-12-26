// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.ReferenceFileEnumerator
using System;
using System.Collections.Generic;
using System.IO;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public static class ReferenceFileEnumerator
    {
        private sealed class PathOrder : global::System.Collections.Generic.IComparer<string>
        {
            public static readonly global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.ReferenceFileEnumerator.PathOrder Instance;

            // PORTED_RVA: 0x4c68480
            static PathOrder()
            {
                Instance = new PathOrder();
            }

            // PORTED_RVA: 0x4c68478
            public PathOrder()
            {
            }

            // PORTED_RVA: 0x4c6805c
            public int Compare(string x, string y)
            {
                int cmp = DepthOf(x).CompareTo(DepthOf(y));
                if (cmp != 0)
                {
                    return cmp;
                }
                int xSep = x.LastIndexOfAny(_separators);
                int ySep = y.LastIndexOfAny(_separators);
                cmp = CompareIgnoringCase(x, 0, Math.Max(xSep, 0), y, 0, Math.Max(ySep, 0));
                if (cmp != 0)
                {
                    return cmp;
                }
                cmp = CompareIgnoringCase(x, xSep + 1, x.Length, y, ySep + 1, y.Length);
                if (cmp != 0)
                {
                    return cmp;
                }
                return string.CompareOrdinal(x, y);
            }

            // PORTED_RVA: 0x4c68228
            private static int DepthOf(string path)
            {
                int depth = 0;
                for (int i = 0; i < path.Length; i++)
                {
                    char c = path[i];
                    if (c == '\\' || c == '/')
                    {
                        depth++;
                    }
                }
                return depth;
            }

            // PORTED_RVA: 0x4c682a0
            private static int CompareIgnoringCase(string x, int xStart, int xEnd, string y, int yStart, int yEnd)
            {
                int xLen = xEnd - xStart;
                int yLen = yEnd - yStart;
                int minLen = Math.Min(xLen, yLen);
                for (int i = 0; i < minLen; i++)
                {
                    char cx = Fold(x[xStart + i]);
                    char cy = Fold(y[yStart + i]);
                    if (cx != cy)
                    {
                        return cx.CompareTo(cy);
                    }
                }
                return xLen.CompareTo(yLen);
            }

            // PORTED_RVA: 0x4c68434
            private static char Fold(char character)
            {
                if (character == '\\')
                {
                    return '/';
                }
                return char.ToUpperInvariant(character);
            }
        }

        private static readonly char[] _separators;
        private static readonly global::System.IO.EnumerationOptions _options;

        // PORTED_RVA: 0x4c67f60
        static ReferenceFileEnumerator()
        {
            _separators = new char[] { '/', '\\' };
            _options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = false,
                AttributesToSkip = 0,
                MatchType = MatchType.Win32,
                MatchCasing = MatchCasing.CaseInsensitive
            };
        }

        // PORTED_RVA: 0x4c6456c
        public static string[] Enumerate(string directory, string pattern)
        {
            string[] files = Directory.GetFiles(directory, pattern, _options);
            Array.Sort(files, PathOrder.Instance);
            return files;
        }

        // PORTED_RVA: 0x4c67e8c
        public static string[] Sort(string[] files)
        {
            string[] copy = (string[])files.Clone();
            Array.Sort(copy, PathOrder.Instance);
            return copy;
        }
    }
}
