// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.JsonReferencesLoader
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public class JsonReferencesLoader
    {
        private readonly global::System.Collections.Generic.Dictionary<string, global::Client.Models.References.ReferencesLoaders.EditorJSONLoader.IEditorReferenceLoader> _loaders;

        // PORTED_RVA: 0x4c65298
        public JsonReferencesLoader(string dataPath)
        {
            _loaders = new Dictionary<string, IEditorReferenceLoader>();
            _loaders.Add("file", new SingleJsonEditorReferenceLoader(dataPath, true));
            _loaders.Add("additive", new AdditiveJsonEditorReferenceLoader(dataPath, true));
            _loaders.Add("directory", new DirectoryJsonEditorReferenceLoader(dataPath, true));
        }

        // PORTED_RVA: 0x4c654d0
        public async global::System.Threading.Tasks.Task<global::System.Collections.Generic.IDictionary<string, object>> LoadAsync(global::System.Collections.Generic.IDictionary<string, object> attributes)
        {
            ReferenceJsonParser.BeginLoad();
            try
            {
                List<string> keys = new List<string>(attributes.Keys);
                IDictionary<string, object>[] loaded = new IDictionary<string, object>[keys.Count];
                try
                {
                    await Task.Run(() => Parallel.For(0, keys.Count, new ParallelOptions
                    {
                        MaxDegreeOfParallelism = Environment.ProcessorCount
                    }, index =>
                    {
                        loaded[index] = LoadReference(attributes, keys[index]);
                    })).ConfigureAwait(false);
                }
                catch (AggregateException ex)
                {
                    ExceptionDispatchInfo.Capture(ex.InnerExceptions[0]).Throw();
                }
                Dictionary<string, object> result = new Dictionary<string, object>(keys.Count);
                for (int i = 0; i < keys.Count; i++)
                {
                    result[keys[i]] = loaded[i];
                }
                return result;
            }
            finally
            {
                ReferenceJsonParser.EndLoad();
            }
        }

        // PORTED_RVA: 0x4c655f0
        private global::System.Collections.Generic.IDictionary<string, object> LoadReference(global::System.Collections.Generic.IDictionary<string, object> attributes, string referenceKey)
        {
            try
            {
                IDictionary<string, object> node = attributes.GetNode(referenceKey);
                string type = node.GetString("type", "");
                return _loaders[type].Load(node);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // PORTED_RVA: 0x4c657ac
        public global::System.Collections.Generic.IEnumerable<string> GetReferenceNeedToUpdate(global::System.Collections.Generic.IDictionary<string, object> attributes, global::System.Collections.Generic.ICollection<string> updatedFiles)
        {
            foreach (string key in attributes.Keys)
            {
                IDictionary<string, object> node = attributes.GetNode(key);
                string type = node.GetString("type", "");
                if (_loaders[type].ContainsFiles(node, updatedFiles))
                {
                    yield return key;
                }
            }
        }

        // PORTED_RVA: 0x4c65890
        public global::System.Collections.Generic.IEnumerable<string> GetOverallFiles(global::System.Collections.Generic.IDictionary<string, object> attributes)
        {
            foreach (string key in attributes.Keys)
            {
                IDictionary<string, object> node = attributes.GetNode(key);
                string type = node.GetString("type", "");
                foreach (string file in _loaders[type].GetFiles(node))
                {
                    yield return file;
                }
            }
        }
    }
}
