// PORTED_CLASS: Assets.Core.Any.Addressable.IAddressableLoader
namespace Assets.Core.Any.Addressable
{
    public interface IAddressableLoader
    {
        global::System.Collections.IEnumerator LoadAsync();
        void Add(string key);
        void AddRange(global::System.Collections.Generic.IEnumerable<string> keys);
        void ReleaseAndUnload();
    }
}
