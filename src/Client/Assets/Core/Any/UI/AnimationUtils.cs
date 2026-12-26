// PORTED_CLASS: Assets.Core.Any.UI.AnimationUtils
using System;
using System.Collections;
using UnityEngine;

namespace Assets.Core.Any.UI
{
    internal static class AnimationUtils
    {
        // PORTED_RVA: 0x53322d0
        public static IEnumerator CreateFloatAnimationRoutine(float from, float to, float duration, Ease easeType, Action<float> onValueChanged, Action onComplete)
        {
            float elapsed = 0f;
            while (true)
            {
                elapsed = Mathf.Clamp(elapsed, 0f, duration);
                float t = Easing.Get(easeType)(elapsed / duration);
                onValueChanged?.Invoke(Mathf.Lerp(from, to, t));
                if (elapsed >= duration)
                {
                    onComplete?.Invoke();
                    yield break;
                }
                yield return null;
                elapsed += Time.deltaTime;
            }
        }
    }
}
