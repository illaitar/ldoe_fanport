// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.ReferenceJsonFileReader
using System.IO;

namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    internal static class ReferenceJsonFileReader
    {
        // PORTED_RVA: 0x4c684e8
        public static string ReadAllText(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}
