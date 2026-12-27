// PORTED_CLASS: Utils.Runtime.CoroutineHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils.Runtime
{
    public static class CoroutineHelper
    {
        // PORTED_RVA: 0x9e79cf4
        public static bool HasDestroyedRects(global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2>> sections)
        {
            foreach (global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2> section in sections)
            {
                if (section.Item1 == null)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x9e79e5c
        public static void SnapRectsToTarget(global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2>> sections)
        {
            foreach (global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2> section in sections)
            {
                if (section.Item1 != null)
                {
                    section.Item1.anchoredPosition = section.Item3;
                }
            }
        }

        // PORTED_RVA: 0x9e79ff0
        // PORTED_RVA: 0x9e7a2d0
        public static global::System.Collections.IEnumerator MoveRectToTarget(global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2>> sections, float duration, global::System.Action onComplete = default)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                foreach (global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2> section in sections)
                {
                    section.Item1.anchoredPosition = global::UnityEngine.Vector2.Lerp(section.Item2, section.Item3, elapsed / duration);
                }
                elapsed += global::UnityEngine.Time.deltaTime;
                yield return null;
            }
            foreach (global::System.ValueTuple<global::UnityEngine.RectTransform, global::UnityEngine.Vector2, global::UnityEngine.Vector2> section in sections)
            {
                section.Item1.anchoredPosition = section.Item3;
            }
            onComplete?.Invoke();
        }

        // PORTED_RVA: 0x9e7a0b0
        // PORTED_RVA: 0x9e7a178
        public static global::System.Collections.IEnumerator FadeCanvasGroup(global::UnityEngine.CanvasGroup canvasGroup, float targetAlpha, float duration, global::System.Action onComplete = default)
        {
            float startAlpha = canvasGroup.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += global::UnityEngine.Time.deltaTime;
                canvasGroup.alpha = global::UnityEngine.Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }
            canvasGroup.alpha = targetAlpha;
            onComplete?.Invoke();
        }
    }
}
