// PORTED_CLASS: LocalPackages.Producer.Runtime.BoundDataTemplate
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class BoundDataTemplate
    {
        internal interface IValueResolver
        {
            object Resolve(ProducerInputBinding binding);
        }

        private readonly struct Entry
        {
            public readonly ProducerInputBinding Binding;
            public readonly ProducerInputTargetSegment[] Segments;

            // PORTED_RVA: 0x5c2702c
            public Entry(ProducerInputBinding binding, ProducerInputTargetSegment[] segments)
            {
                Binding = binding;
                Segments = segments;
            }
        }

        private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
        {
            // PORTED_RVA: 0x5c286d4
            public static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

            // PORTED_RVA: 0x5c286b4
            public new bool Equals(object x, object y) => ReferenceEquals(x, y);

            // PORTED_RVA: 0x5c286c0
            public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);

            // PORTED_RVA: 0x5c286cc
            public ReferenceEqualityComparer()
            {
            }
        }

        // PORTED_RVA: 0x5c28640
        private static readonly Entry[] EmptyEntries = new Entry[0];

        private readonly object _fallbackValue;
        private readonly ProducerInputBinding _rootBinding;
        private readonly Entry[] _entries;

        // PORTED_RVA: 0x5c26a38
        public bool HasBindings => _rootBinding != null || _entries.Length != 0;

        // PORTED_RVA: 0x5c26a68
        public int BindingCount { get; }

        // PORTED_RVA: 0x5c26a70
        private BoundDataTemplate(object fallbackValue, ProducerInputBinding rootBinding, Entry[] entries)
        {
            _fallbackValue = fallbackValue;
            _rootBinding = rootBinding;
            _entries = entries ?? EmptyEntries;
            BindingCount = _entries.Length + (_rootBinding != null ? 1 : 0);
        }

        // PORTED_RVA: 0x5c26b44
        public static BoundDataTemplate Create(string rootJsonKey, object fallbackValue, IEnumerable<ProducerInputBinding> bindings)
        {
            if (bindings == null || string.IsNullOrEmpty(rootJsonKey))
                return new BoundDataTemplate(fallbackValue, null, EmptyEntries);

            ProducerInputBinding rootBinding = null;
            List<Entry> entries = null;

            foreach (ProducerInputBinding binding in bindings)
            {
                if (binding == null)
                    continue;

                if (!binding.Target.MatchesRoot(rootJsonKey))
                    continue;

                if (binding.Target.IsRoot)
                {
                    rootBinding = binding;
                }
                else
                {
                    if (entries == null)
                        entries = new List<Entry>(2);

                    entries.Add(new Entry(binding, binding.Target.Segments));
                }
            }

            Entry[] entryArray = entries == null || entries.Count == 0 ? EmptyEntries : entries.ToArray();
            return new BoundDataTemplate(fallbackValue, rootBinding, entryArray);
        }

        // PORTED_RVA: 0x5c2705c
        public object[] CreateValueBuffer()
        {
            return BindingCount == 0 ? Array.Empty<object>() : new object[BindingCount];
        }

        // PORTED_RVA: 0x65bd4fc
        public void CaptureValues<TResolver>(TResolver resolver, object[] values) where TResolver : struct, IValueResolver
        {
            int offset = 0;
            if (_rootBinding != null)
            {
                values[0] = resolver.Resolve(_rootBinding);
                offset = 1;
            }

            for (int i = 0; i < _entries.Length; i++)
            {
                values[offset + i] = resolver.Resolve(_entries[i].Binding);
            }
        }

        // PORTED_RVA: 0x65bd8f4
        public bool UpdateValues<TResolver>(TResolver resolver, object[] values) where TResolver : struct, IValueResolver
        {
            bool changed = false;
            int offset = 0;
            if (_rootBinding != null)
            {
                changed = UpdateValue(values, 0, resolver.Resolve(_rootBinding));
                offset = 1;
            }

            for (int i = 0; i < _entries.Length; i++)
            {
                changed |= UpdateValue(values, offset + i, resolver.Resolve(_entries[i].Binding));
            }

            return changed;
        }

        // PORTED_RVA: 0x5c27120
        public object EvaluateResolved(object[] values)
        {
            object root;
            int offset;
            if (_rootBinding != null)
            {
                root = values[0];
                offset = 1;
            }
            else
            {
                root = _fallbackValue;
                offset = 0;
            }

            if (_entries.Length == 0)
                return root;

            return MaterializeNested(root, _entries, values, offset);
        }

        // PORTED_RVA: 0x5c271f0
        private static object MaterializeNested(object rootValue, Entry[] entries, object[] values, int valueOffset)
        {
            Dictionary<object, object> copies = entries.Length > 1
                ? new Dictionary<object, object>(entries.Length * 2 + 2, ReferenceEqualityComparer.Instance)
                : null;

            object copy = CopyContainer(rootValue, copies);
            if (copy == null)
            {
                if (rootValue != null)
                    return rootValue;

                copy = CreateContainerFor(entries[0].Segments[0], copies);
            }

            for (int i = 0; i < entries.Length; i++)
            {
                Apply(copy, entries[i].Segments, values[valueOffset + i], copies);
            }

            return copy;
        }

        // PORTED_RVA: 0x5c27e48
        private static bool UpdateValue(object[] values, int index, object value)
        {
            if (CanReuseValue(values[index], value))
                return false;

            values[index] = value;
            return true;
        }

        // PORTED_RVA: 0x5c27f34
        private static bool CanReuseValue(object previous, object current)
        {
            if (IsStableValue(previous) && IsStableValue(current))
                return Equals(previous, current);

            return ReferenceEquals(previous, current);
        }

        // PORTED_RVA: 0x5c27fdc
        private static bool IsStableValue(object value)
        {
            return value == null || value is string || value.GetType().IsValueType;
        }

        // PORTED_RVA: 0x5c27cfc
        private static void Apply(object root, ProducerInputTargetSegment[] segments, object value, Dictionary<object, object> copies)
        {
            object current = root;
            for (int i = 0; i < segments.Length; i++)
            {
                bool isLast = i == segments.Length - 1;
                ProducerInputTargetSegment next = isLast ? default : segments[i + 1];
                ProducerInputTargetSegment segment = segments[i];

                current = segment.IsIndex
                    ? ApplyIndex(current, segment.Index, next, isLast, value, copies)
                    : ApplyKey(current, segment.Key, next, isLast, value, copies);

                if (current == null)
                    return;
            }
        }

        // PORTED_RVA: 0x5c28024
        private static object ApplyKey(object current, string key, ProducerInputTargetSegment next, bool isLast, object value, Dictionary<object, object> copies)
        {
            if (!(current is IDictionary<string, object> dict))
                return null;

            if (isLast)
            {
                dict[key] = value;
                return current;
            }

            if (!dict.TryGetValue(key, out object child) || child == null)
            {
                child = CreateContainerFor(next, copies);
                dict[key] = child;
                return child;
            }

            object copy = CopyContainer(child, copies);
            if (copy == null)
                return null;

            if (!ReferenceEquals(copy, child))
                dict[key] = copy;

            return copy;
        }

        // PORTED_RVA: 0x5c282c4
        private static object ApplyIndex(object current, int index, ProducerInputTargetSegment next, bool isLast, object value, Dictionary<object, object> copies)
        {
            if (index < 0 || !(current is IList list))
                return null;

            while (list.Count <= index)
                list.Add(null);

            if (isLast)
            {
                list[index] = value;
                return current;
            }

            object child = list[index];
            if (child == null)
            {
                child = CreateContainerFor(next, copies);
                list[index] = child;
                return child;
            }

            object copy = CopyContainer(child, copies);
            if (copy == null)
                return null;

            if (!ReferenceEquals(copy, child))
                list[index] = copy;

            return copy;
        }

        // PORTED_RVA: 0x5c27c18
        private static object CreateContainerFor(ProducerInputTargetSegment segment, Dictionary<object, object> copies)
        {
            object container = segment.IsIndex ? (object)new List<object>() : new Dictionary<string, object>();
            RegisterWritable(container, copies);
            return container;
        }

        // PORTED_RVA: 0x5c27408
        private static object CopyContainer(object value, Dictionary<object, object> copies)
        {
            if (value == null)
                return null;

            if (copies != null && copies.TryGetValue(value, out object existing))
                return existing;

            object copy;
            if (value is IDictionary<string, object> genericDict)
            {
                copy = new Dictionary<string, object>(genericDict);
            }
            else if (value is IDictionary rawDict)
            {
                Dictionary<string, object> dict = new Dictionary<string, object>(rawDict.Count);
                foreach (DictionaryEntry entry in rawDict)
                {
                    string key = entry.Key?.ToString();
                    if (!string.IsNullOrEmpty(key))
                        dict[key] = entry.Value;
                }
                copy = dict;
            }
            else if (value is IList<object> genericList)
            {
                copy = new List<object>(genericList);
            }
            else if (value is IList rawList && !(value is string))
            {
                List<object> list = new List<object>(rawList.Count);
                foreach (object item in rawList)
                    list.Add(item);
                copy = list;
            }
            else
            {
                return null;
            }

            if (copies != null && copy != null)
            {
                copies[value] = copy;
                copies[copy] = copy;
            }

            return copy;
        }

        // PORTED_RVA: 0x5c285dc
        private static void RegisterWritable(object value, Dictionary<object, object> copies)
        {
            if (copies != null)
                copies[value] = value;
        }
    }
}
