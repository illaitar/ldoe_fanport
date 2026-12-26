// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.DirectoryJsonEditorReferenceLoader
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public class DirectoryJsonEditorReferenceLoader : global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.IEditorReferenceLoader
    {
        private readonly bool _cacheStrings;
        private readonly string _dataPath;

        // PORTED_RVA: 0x4c64310
        public DirectoryJsonEditorReferenceLoader(string dataPath, bool cacheStrings = true)
        {
            _dataPath = dataPath;
            _cacheStrings = cacheStrings;
        }

        // PORTED_RVA: 0x4c6434c
        public global::System.Collections.Generic.IDictionary<string, object> Load(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            string folder = referenceValue.GetString("folder", "");
            string pattern = referenceValue.GetString("pattern", "");
            string directory = Path.Combine(_dataPath, folder);
            string loader = referenceValue.GetString("loader", "");
            if (!Directory.Exists(directory))
            {
                return new Dictionary<string, object>();
            }
            string[] files = ReferenceFileEnumerator.Enumerate(directory, pattern);
            if (files.Length == 0)
            {
                return new Dictionary<string, object>();
            }
            if (string.Equals(loader, "chunked", StringComparison.Ordinal))
            {
                return LoadFilesChunked(files);
            }
            return LoadFiles(files);
        }

        // PORTED_RVA: 0x4c64640
        private global::System.Collections.Generic.IDictionary<string, object> LoadFiles(string[] files)
        {
            IDictionary<string, object>[] loaded = new IDictionary<string, object>[files.Length];
            string[] errors = new string[files.Length];
            Parallel.For(0, files.Length, new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount
            }, index =>
            {
                try
                {
                    loaded[index] = ReferenceJsonParser.ParseFile(files[index], _cacheStrings);
                }
                catch (Exception ex)
                {
                    errors[index] = ex.Message;
                }
            });
            Dictionary<string, object> result = new Dictionary<string, object>(files.Length);
            for (int i = 0; i < files.Length; i++)
            {
                if (errors[i] == null && loaded[i] != null)
                {
                    result[Path.GetFileNameWithoutExtension(files[i])] = loaded[i];
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4c64958
        private global::System.Collections.Generic.IDictionary<string, object> LoadFilesChunked(string[] files)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            for (int i = 0; i < files.Length; i++)
            {
                try
                {
                    string file = files[i];
                    string key = Path.GetFileNameWithoutExtension(file);
                    result[key] = new LazyJsonFileNode(file, _cacheStrings);
                }
                catch (Exception)
                {
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4c64b94
        public global::System.Collections.Generic.IEnumerable<string> GetFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue)
        {
            string folder = referenceValue.GetString("folder", "");
            string pattern = referenceValue.GetString("pattern", "");
            string directory = Path.Combine(_dataPath, folder);
            if (!Directory.Exists(directory))
            {
                yield break;
            }
            string[] files = ReferenceFileEnumerator.Enumerate(directory, pattern);
            for (int i = 0; i < files.Length; i++)
            {
                yield return files[i];
            }
        }

        // PORTED_RVA: 0x4c64c64
        public bool ContainsFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue, global::System.Collections.Generic.ICollection<string> updatedFiles)
        {
            string folder = referenceValue.GetString("folder", "");
            string pattern = referenceValue.GetString("pattern", "");
            string directory = Path.Combine(_dataPath, folder);
            if (!Directory.Exists(directory))
            {
                return false;
            }
            return Directory.GetFiles(directory, pattern, SearchOption.AllDirectories).Any(updatedFiles.Contains);
        }
    }
}
