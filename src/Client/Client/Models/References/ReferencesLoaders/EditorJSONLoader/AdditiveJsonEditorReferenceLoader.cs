// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.AdditiveJsonEditorReferenceLoader
using System;
using System.Collections.Generic;
using System.Linq;
using Client.Models.References.ReferencesLoaders.Helpers;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public class AdditiveJsonEditorReferenceLoader : global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.IEditorReferenceLoader
    {
        private readonly bool _cacheStrings;
        private readonly string _dataPath;

        // PORTED_RVA: 0x4c63750
        public AdditiveJsonEditorReferenceLoader(string dataPath, bool cacheStrings = true)
        {
            _dataPath = dataPath;
            _cacheStrings = cacheStrings;
        }

        // PORTED_RVA: 0x4c6378c
        public global::System.Collections.Generic.IDictionary<string, object> Load(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            string loader = referenceValue.GetString("loader", "");
            foreach (string path in referenceValue.GetStringList("paths"))
            {
                if (string.Equals(loader, "chunked", StringComparison.Ordinal))
                {
                    ChunkLoadingHelper.CreateLoader(result, _dataPath, path);
                }
                else
                {
                    foreach (KeyValuePair<string, object> kvp in ReferenceJsonParser.ParseFile(_dataPath + path, _cacheStrings))
                    {
                        result[kvp.Key] = kvp.Value;
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4c63d00
        public global::System.Collections.Generic.IEnumerable<string> GetFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            foreach (string path in referenceValue.GetStringList("paths"))
            {
                yield return _dataPath + path;
            }
        }

        // PORTED_RVA: 0x4c63dd0
        public bool ContainsFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue, global::System.Collections.Generic.ICollection<string> updatedFiles)
        {
            return referenceValue.GetStringList("paths").Any(path => updatedFiles.Contains(_dataPath + path));
        }
    }
}
