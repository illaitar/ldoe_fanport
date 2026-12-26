// PORTED_CLASS: Client.Models.References.ReferencesLoaders.UnityCached.UnityCacheReferencesLoader
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Client.Models.References.ReferencesLoaders.EditorJSONLoader;
using Extensions;
using fastJSON;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.UnityCached
{
    public static class UnityCacheReferencesLoader
    {
        public static global::System.Collections.Generic.IDictionary<string, object> UpdatedReferences;
        private static readonly string DataPath;
        private static readonly global::System.Collections.Concurrent.ConcurrentDictionary<string, long> _filesTable;
        private static readonly global::System.Collections.Generic.Dictionary<string, object> _lastLoadedReferences;

        // PORTED_RVA: 0x4b406ac
        static UnityCacheReferencesLoader()
        {
            UpdatedReferences = EmptyRaw.Default;
            DataPath = Application.dataPath + "/References/";
            _filesTable = new ConcurrentDictionary<string, long>();
            _lastLoadedReferences = new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x4b3fdc4
        public static void Reset()
        {
            _filesTable.Clear();
            _lastLoadedReferences.Clear();
            UpdatedReferences.Clear();
        }

        // PORTED_RVA: 0x4b3fee8
        public static async global::System.Threading.Tasks.Task<global::System.Collections.Generic.IDictionary<string, object>> Load()
        {
            IDictionary<string, object> attributes = (IDictionary<string, object>)JSON.Parse(File.ReadAllText(DataPath + "references.json"), true);
            JsonReferencesLoader loader = new JsonReferencesLoader(DataPath);
            HashSet<string> updatedFiles = new HashSet<string>(UpdateFilesTable(loader, attributes));
            UpdatedReferences = await Load(loader, attributes, updatedFiles).ConfigureAwait(false);
            foreach (KeyValuePair<string, object> kvp in UpdatedReferences)
            {
                _lastLoadedReferences[kvp.Key] = kvp.Value;
            }
            return new Dictionary<string, object>(_lastLoadedReferences);
        }

        // PORTED_RVA: 0x4b3ffd4
        private static global::System.Collections.Generic.ICollection<string> UpdateFilesTable(global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.JsonReferencesLoader loader, global::System.Collections.Generic.IDictionary<string, object> attributes)
        {
            ConcurrentDictionary<string, string> updatedFiles = new ConcurrentDictionary<string, string>();
            Parallel.ForEach(loader.GetOverallFiles(attributes), filePath =>
            {
                if (_filesTable.TryGetValue(filePath, out long lastTicks) && lastTicks == File.GetLastWriteTimeUtc(filePath).Ticks)
                {
                    return;
                }
                _filesTable[filePath] = File.GetLastWriteTimeUtc(filePath).Ticks;
                updatedFiles[filePath] = filePath;
            });
            return updatedFiles.Keys;
        }

        // PORTED_RVA: 0x4b4017c
        private static global::System.Threading.Tasks.Task<global::System.Collections.Generic.IDictionary<string, object>> Load(global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.JsonReferencesLoader loader, global::System.Collections.Generic.IDictionary<string, object> attributes, global::System.Collections.Generic.ICollection<string> updatedFiles)
        {
            HashSet<string> needToUpdate = new HashSet<string>(loader.GetReferenceNeedToUpdate(attributes, updatedFiles));
            needToUpdate.Add("player");
            foreach (string key in attributes.Keys.ToList().Where(key => !needToUpdate.Contains(key)))
            {
                attributes.Remove(key);
            }
            return loader.LoadAsync(attributes);
        }
    }
}
