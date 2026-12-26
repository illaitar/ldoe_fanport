// PORTED_CLASS: Client.Helpers.ReferencesHelper
namespace Client.Helpers
{
    public static class ReferencesHelper
    {
        // PORTED_RVA: 0x4eba5c4
        public static global::Framework.Legacy.Core.Value.IValue CreateReferenceFromFolder(string referencesFile)
        {
            global::Framework.Legacy.Core.Decoder.JsonDecoder decoder = new global::Framework.Legacy.Core.Decoder.JsonDecoder();
            global::Framework.Legacy.Core.Value.IValue root = decoder.Decode(ReadReferencesFile(referencesFile));
            global::System.Collections.Generic.Dictionary<string, global::Framework.Legacy.Core.Value.IValue> references =
                new global::System.Collections.Generic.Dictionary<string, global::Framework.Legacy.Core.Value.IValue>();
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Framework.Legacy.Core.Value.IValue> entry in root["references"].AsDictionary())
            {
                references[entry.Key] = decoder.Decode(ReadReferencesFile(entry.Value.AsString()));
            }

            global::System.Collections.Generic.Dictionary<string, global::Framework.Legacy.Core.Value.IValue> result =
                new global::System.Collections.Generic.Dictionary<string, global::Framework.Legacy.Core.Value.IValue>();
            result["version"] = root["version"];
            result["references"] = new global::Framework.Legacy.Core.Value.DictionaryValue(references);
            return new global::Framework.Legacy.Core.Value.DictionaryValue(result);
        }

        // PORTED_RVA: 0x4ebabd4
        private static byte[] ReadReferencesFile(string relativePath)
        {
            if (global::Assets.Core.Any.BuildExtensions.BuildEmbeddedContent.TryGetOfflineServerFile(relativePath, out byte[] embeddedBytes))
            {
                return embeddedBytes;
            }

            if (global::Assets.Core.Any.BuildExtensions.BuildEmbeddedContent.HasOfflineServerReferences)
            {
                throw new global::System.IO.FileNotFoundException("'" + relativePath + "' is missing from the offline server references embedded into the build");
            }

            string path = global::UnityEngine.Application.dataPath + "/../../Common/References/" + relativePath;
            return new global::Framework.Legacy.Core.Loader.FileLoader(path).Load();
        }
    }
}
