// PORTED_CLASS: frame8.Logic.Misc.Visual.UI.IScrollRectProxy
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace frame8.Logic.Misc.Visual.UI
{
    public interface IScrollRectProxy
    {
        event global::System.Action<double> ScrollPositionChanged;
        global::UnityEngine.GameObject gameObject { get; }
        bool IsInitialized { get; }
        global::UnityEngine.Vector2 Velocity { get; set; }
        bool IsHorizontal { get; }
        bool IsVertical { get; }
        global::UnityEngine.RectTransform Content { get; }
        global::UnityEngine.RectTransform Viewport { get; }
        double ContentInsetFromViewportStart { get; }
        double ContentInsetFromViewportEnd { get; }
        void SetNormalizedPosition(double normalizedPosition);
        double GetNormalizedPosition();
        double GetContentSize();
        double GetViewportSize();
        void StopMovement();
    }
}
