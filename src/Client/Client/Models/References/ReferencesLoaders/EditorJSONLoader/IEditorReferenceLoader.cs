// PORTED_CLASS: Client.Models.References.ReferencesLoaders.EditorJSONLoader.IEditorReferenceLoader
namespace Client.Models.References.ReferencesLoaders.EditorJSONLoader
{
    public interface IEditorReferenceLoader
    {
        global::System.Collections.Generic.IDictionary<string, object> Load(global::System.Collections.Generic.IDictionary<string, object> referenceValue);
        global::System.Collections.Generic.IEnumerable<string> GetFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue);
        bool ContainsFiles(global::System.Collections.Generic.IDictionary<string, object> referenceValue, global::System.Collections.Generic.ICollection<string> updatedFiles);
    }
}
