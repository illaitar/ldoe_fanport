// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.SingleJsonEditorReferenceLoader
using System;
using System.Collections.Generic;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public class SingleJsonEditorReferenceLoader : global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.IEditorReferenceLoader
    {
        private readonly bool _cacheStrings;
        private readonly string _dataPath;

        // PORTED_RVA: 0x4c65494
        public SingleJsonEditorReferenceLoader(string dataPath, bool cacheStrings = true)
        {
            _dataPath = dataPath;
            _cacheStrings = cacheStrings;
        }

        // PORTED_RVA: 0x4c68598
        public global::System.Collections.Generic.IDictionary<string, object> Load(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            string loader = referenceValue.GetString("loader", "");
            string path = _dataPath + referenceValue.GetString("path", "");
            if (string.Equals(loader, "chunked", StringComparison.Ordinal))
            {
                return new LazyJsonFileNode(path, _cacheStrings);
            }
            return ReferenceJsonParser.ParseFile(path, _cacheStrings);
        }

        // PORTED_RVA: 0x4c686f4
        public global::System.Collections.Generic.IEnumerable<string> GetFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            yield return _dataPath + referenceValue.GetString("path", "");
        }

        // PORTED_RVA: 0x4c687c4
        public bool ContainsFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue, global::System.Collections.Generic.ICollection<string> updatedFiles)
        {
            return updatedFiles.Contains(_dataPath + referenceValue.GetString("path", ""));
        }
    }
}
