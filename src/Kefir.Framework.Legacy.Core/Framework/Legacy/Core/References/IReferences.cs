// PORTED_CLASS: Framework.Legacy.Core.References.IReferences
namespace Framework.Legacy.Core.References
{
    public interface IReferences
    {
        string Version { get; }
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T> Get<T>(string key) where T : class;
    }
}
