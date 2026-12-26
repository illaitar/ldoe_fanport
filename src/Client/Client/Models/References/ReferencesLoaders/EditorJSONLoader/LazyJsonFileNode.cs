// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.LazyJsonFileNode
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    internal sealed class LazyJsonFileNode : global::System.Collections.Generic.IDictionary<string, object>, global::System.Collections.Generic.ICollection<global::System.Collections.Generic.KeyValuePair<string, object>>, global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object>>, global::System.Collections.IEnumerable
    {
        private readonly string _filePath;
        private readonly bool _cacheStrings;
        private global::System.Collections.Generic.IDictionary<string, object> _node;

        // PORTED_RVA: 0x4c67278
        public int Count => EnsureNode().Count;

        // PORTED_RVA: 0x4c67460
        public bool IsReadOnly => false;

        // PORTED_RVA: 0x4c67468
        public global::System.Collections.Generic.ICollection<string> Keys => EnsureNode().Keys;

        // PORTED_RVA: 0x4c67514
        public global::System.Collections.Generic.ICollection<object> Values => EnsureNode().Values;

        public object this[string key]
        {
            // PORTED_RVA: 0x4c675c0
            get => EnsureNode()[key];
            // PORTED_RVA: 0x4c67670
            set => EnsureNode()[key] = value;
        }

        // PORTED_RVA: 0x4c64b58
        public LazyJsonFileNode(string filePath, bool cacheStrings)
        {
            _filePath = filePath;
            _cacheStrings = cacheStrings;
        }

        // PORTED_RVA: 0x4c67734
        public bool ContainsKey(string key) => EnsureNode().ContainsKey(key);

        // PORTED_RVA: 0x4c677e8
        public bool TryGetValue(string key, out object value) => EnsureNode().TryGetValue(key, out value);

        // PORTED_RVA: 0x4c678ac
        public void Add(string key, object value) => EnsureNode().Add(key, value);

        // PORTED_RVA: 0x4c67970
        public bool Remove(string key) => EnsureNode().Remove(key);

        // PORTED_RVA: 0x4c67a24
        public void Add(global::System.Collections.Generic.KeyValuePair<string, object> item) => EnsureNode().Add(item);

        // PORTED_RVA: 0x4c67ae8
        public void Clear() => EnsureNode().Clear();

        // PORTED_RVA: 0x4c67b94
        public bool Contains(global::System.Collections.Generic.KeyValuePair<string, object> item) => EnsureNode().Contains(item);

        // PORTED_RVA: 0x4c67c58
        public void CopyTo(global::System.Collections.Generic.KeyValuePair<string, object>[] array, int arrayIndex) => EnsureNode().CopyTo(array, arrayIndex);

        // PORTED_RVA: 0x4c67d1c
        public bool Remove(global::System.Collections.Generic.KeyValuePair<string, object> item) => EnsureNode().Remove(item);

        // PORTED_RVA: 0x4c67de0
        public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, object>> GetEnumerator() => EnsureNode().GetEnumerator();

        // PORTED_RVA: 0x4c67e88
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        // PORTED_RVA: 0x4c67320
        private global::System.Collections.Generic.IDictionary<string, object> EnsureNode()
        {
            if (_node == null)
            {
                if (!File.Exists(_filePath))
                {
                    throw new FileNotFoundException("Reference file was not found: " + _filePath, _filePath);
                }
                _node = ReferenceJsonParser.ParseFile(_filePath, _cacheStrings) ?? EmptyRaw.Default;
            }
            return _node;
        }
    }
}
