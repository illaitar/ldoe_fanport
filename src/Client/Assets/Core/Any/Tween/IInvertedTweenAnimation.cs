// PORTED_CLASS: Assets.Core.Any.Tween.IInvertedTweenAnimation
namespace Assets.Core.Any.Tween
{
    public interface IInvertedTweenAnimation
    {
        void Play(bool immediately = false, global::UnityEngine.MonoBehaviour hostGameObject = default);
        void PlayInvert(bool immediately = false, global::UnityEngine.MonoBehaviour hostGameObject = default);
    }
}
