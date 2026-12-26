// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.ObsoleteUnityReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Models.References.ReferencesLoaders.EditorJSONLoader;
using Extensions;
using fastJSON;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class ObsoleteUnityReferencesLoader
    {
#pragma warning disable 0067
        // PORTED_RVA: 0x4b45128
        // PORTED_RVA: 0x4b451d8
        public event Action<int> OnLoad;

        // PORTED_RVA: 0x4b45288
        // PORTED_RVA: 0x4b45338
        public event Action<string> OnLoadFail;
#pragma warning restore 0067

        // PORTED_RVA: 0x4b457d4
        public ObsoleteUnityReferencesLoader()
        {
        }

        // PORTED_RVA: 0x4b453e8
        public void Load(List<string> referenceUrls, string checksum)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x4b45420
        public IDictionary<string, object> Load()
        {
            string dataPath = Application.dataPath + "/References/";
            string json = File.ReadAllText(dataPath + "references.json");
            JsonReferencesLoader loader = new JsonReferencesLoader(dataPath);
            Task<IDictionary<string, object>> task = loader.LoadAsync((IDictionary<string, object>)JSON.Parse(json, true));
            while (!task.IsCompleted)
            {
            }

            return ReconvertReferences(task.Result);
        }

        // PORTED_RVA: 0x4b455c4
        private IDictionary<string, object> ReconvertReferences(IDictionary<string, object> repositories)
        {
            IDictionary<string, object> player = repositories.GetNode("player");
            MemoryStream stream = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(stream);
            new DictSerializer(repositories, writer).Write();
            stream.Seek(0L, SeekOrigin.Begin);
            BinaryReader reader = new BinaryReader(stream);
            DictSerializer deserializer = new DictSerializer(reader);
            deserializer.Read();
            IDictionary<string, object> data = deserializer.GetData();
            data["player"] = player;
            stream.Close();
            return data;
        }
    }
}
