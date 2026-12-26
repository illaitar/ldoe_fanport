// PORTED_CLASS: Assets.Core.Any.IFollowTarget
namespace Assets.Core.Any
{
    public interface IFollowTarget
    {
        bool IsAvailable { get; }
        global::UnityEngine.Vector3 GetPosition();
        void Dispose();
        void DisposeIfNeeded();
    }
}
