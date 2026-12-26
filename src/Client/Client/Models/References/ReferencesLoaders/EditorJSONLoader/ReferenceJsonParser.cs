// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.ReferenceJsonParser
using System.Collections.Generic;
using fastJSON;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public static class ReferenceJsonParser
    {
        // PORTED_RVA: 0x4c5ce94
        public static global::System.Collections.Generic.IDictionary<string, object> Parse(string text, bool cacheStrings, string sourcePath)
        {
            return ParseText(text, cacheStrings, sourcePath);
        }

        // PORTED_RVA: 0x4c63ce4
        public static global::System.Collections.Generic.IDictionary<string, object> ParseFile(string filePath, bool cacheStrings)
        {
            return ParseText(ReferenceJsonFileReader.ReadAllText(filePath), cacheStrings, filePath);
        }

        // PORTED_RVA: 0x4c684f0
        private static global::System.Collections.Generic.IDictionary<string, object> ParseText(string text, bool cacheStrings, string sourcePath)
        {
            return (IDictionary<string, object>)JSON.Parse(text, cacheStrings);
        }

        // PORTED_RVA: 0x4c671f8
        public static void BeginLoad()
        {
        }

        // PORTED_RVA: 0x4c68594
        public static void EndLoad()
        {
        }
    }
}
