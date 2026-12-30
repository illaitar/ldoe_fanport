// PORTED_CLASS: Client.Models.References.ILazyRepositoryNode
using System.Collections.Generic;

namespace Client.Models.References
{
    public interface ILazyRepositoryNode : global::Extensions.ILazyRawNode
    {
    }

    public interface ILazyDiskSection : IDictionary<string, object>
    {
        bool TryMaterializeChild(string key, out IDictionary<string, object> value);
        bool ContainsChildKey(string key);
        ICollection<string> ChildKeys { get; }
        int ChildCount { get; }
    }

    public interface ILazySingleRootNode : ILazyRepositoryNode
    {
        ILazyDiskSection CreateDiskLazySection();
    }
}
