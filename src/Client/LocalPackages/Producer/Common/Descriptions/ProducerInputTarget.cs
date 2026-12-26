// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerInputTarget
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerInputTarget
    {
        // PORTED_RVA: 0x44d0034
        private static readonly ProducerInputTargetSegment[] EmptySegments = Array.Empty<ProducerInputTargetSegment>();

        // PORTED_RVA: 0x44cf604
        public string Root { get; }

        // PORTED_RVA: 0x44cf60c
        public ProducerInputTargetSegment[] Segments { get; }

        // PORTED_RVA: 0x44cf614
        public string Path { get; }

        // PORTED_RVA: 0x44cf61c
        public bool IsValid => !string.IsNullOrEmpty(Root);

        // PORTED_RVA: 0x44cf63c
        public bool IsRoot => Segments.Length == 0;

        // PORTED_RVA: 0x44cf65c
        private ProducerInputTarget(string root, ProducerInputTargetSegment[] segments)
        {
            Root = root ?? string.Empty;
            Segments = segments ?? EmptySegments;
            Path = BuildPath(Root, Segments);
        }

        // PORTED_RVA: 0x44cf3fc
        public static ProducerInputTarget Create(string root)
        {
            return new ProducerInputTarget(root, EmptySegments);
        }

        // PORTED_RVA: 0x44cf8c8
        public static ProducerInputTarget Create(string root, IEnumerable<ProducerInputTargetSegment> segments)
        {
            if (segments == null)
            {
                return new ProducerInputTarget(root, EmptySegments);
            }

            return new ProducerInputTarget(root, ToArray(segments));
        }

        // PORTED_RVA: 0x44cfd74
        public ProducerInputTarget AppendKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return this;
            }

            return Append(ProducerInputTargetSegment.ForKey(key));
        }

        // PORTED_RVA: 0x44cff50
        public ProducerInputTarget AppendIndex(int index)
        {
            if (index < 0)
            {
                return this;
            }

            return Append(ProducerInputTargetSegment.ForIndex(index));
        }

        // PORTED_RVA: 0x44cffe0
        public bool MatchesRoot(string rootJsonKey)
        {
            return !string.IsNullOrEmpty(Root) && string.Equals(Root, rootJsonKey, StringComparison.Ordinal);
        }

        // PORTED_RVA: 0x44d002c
        public override string ToString()
        {
            return Path;
        }

        // PORTED_RVA: 0x44cfe0c
        private ProducerInputTarget Append(ProducerInputTargetSegment segment)
        {
            if (string.IsNullOrEmpty(Root))
            {
                return this;
            }

            ProducerInputTargetSegment[] next = new ProducerInputTargetSegment[Segments.Length + 1];
            for (int i = 0; i < Segments.Length; i++)
            {
                next[i] = Segments[i];
            }

            next[Segments.Length] = segment;
            return new ProducerInputTarget(Root, next);
        }

        // PORTED_RVA: 0x44cf970
        private static ProducerInputTargetSegment[] ToArray(IEnumerable<ProducerInputTargetSegment> segments)
        {
            if (segments is ProducerInputTargetSegment[] array)
            {
                return array.Length == 0 ? EmptySegments : array;
            }

            List<ProducerInputTargetSegment> list = new List<ProducerInputTargetSegment>();
            foreach (ProducerInputTargetSegment segment in segments)
            {
                list.Add(segment);
            }

            return list.Count == 0 ? EmptySegments : list.ToArray();
        }

        // PORTED_RVA: 0x44cf74c
        private static string BuildPath(string root, ProducerInputTargetSegment[] segments)
        {
            if (string.IsNullOrEmpty(root))
            {
                return string.Empty;
            }

            if (segments == null || segments.Length == 0)
            {
                return root;
            }

            StringBuilder sb = new StringBuilder(root);
            for (int i = 0; i < segments.Length; i++)
            {
                ProducerInputTargetSegment segment = segments[i];
                if (segment.IsIndex)
                {
                    sb.Append('[');
                    sb.Append(segment.Index);
                    sb.Append(']');
                }
                else
                {
                    sb.Append('.');
                    sb.Append(segment.Key);
                }
            }

            return sb.ToString();
        }
    }
}
