// PORTED_CLASS: Assets.Core.Any.IPlaceholderOwner
namespace Assets.Core.Any
{
    public interface IPlaceholderOwner
    {
        bool TryGetPlaceholder(string name, out global::UnityEngine.Transform placeholder);
        bool TryGetGameObject(string prefabName, out global::UnityEngine.GameObject element);
        void Instantiate(string placeholderName, string prefabName, global::UnityEngine.GameObject prefab);
        void Remove(string prefabName);
    }
}
