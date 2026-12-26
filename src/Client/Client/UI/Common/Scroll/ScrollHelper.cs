// PORTED_CLASS: Client.UI.Common.Scroll.ScrollHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common.Scroll
{
    public static class ScrollHelper
    {
        // PORTED_RVA: 0x48ef6a4
        public static void AnimateHorizontalToPosition(this ScrollRect scroll, float normalizedPosition, LineAnimation scrollAnimation, Action animationCallBack = null)
        {
            scrollAnimation.Stop();
            scroll.StopMovement();
            RectTransform content = scroll.content;
            Vector3 localPosition = content.localPosition;
            float xOffset = content.anchoredPosition.x - localPosition.x;
            float targetX = content.pivot.x * content.sizeDelta.x + normalizedPosition - xOffset;
            scrollAnimation.From = localPosition;
            scrollAnimation.To = new Vector3(targetX, localPosition.y, localPosition.z);
            scrollAnimation.AddOnFinish(delegate
            {
                animationCallBack?.Invoke();
            });
            scrollAnimation.Play();
        }

        // PORTED_RVA: 0x48ef838
        private static void AnimateToAnchoredPosition(this ScrollRect scroll, Vector3 scrollPositionVector, LineAnimation scrollAnimation, Action animationCallBack = null)
        {
            scrollAnimation.Stop();
            scroll.StopMovement();
            scrollAnimation.From = scroll.content.anchoredPosition;
            scrollAnimation.To = scrollPositionVector;
            scrollAnimation.AddOnFinish(delegate
            {
                animationCallBack?.Invoke();
            });
            scrollAnimation.Play();
        }

        // PORTED_RVA: 0x48ef988
        public static void AnimateHorizontalToAnchoredPosition(this ScrollRect scroll, float position, LineAnimation scrollAnimation, Action animationCallBack = null)
        {
            Vector2 anchoredPosition = scroll.content.anchoredPosition;
            scroll.AnimateToAnchoredPosition(new Vector3(position, anchoredPosition.y, 0f), scrollAnimation, animationCallBack);
        }

        // PORTED_RVA: 0x48ef9e0
        public static void AnimateVerticalToAnchoredPosition(this ScrollRect scroll, float position, LineAnimation scrollAnimation, Action animationCallBack = null)
        {
            Vector2 anchoredPosition = scroll.content.anchoredPosition;
            scroll.AnimateToAnchoredPosition(new Vector3(anchoredPosition.x, position, 0f), scrollAnimation, animationCallBack);
        }

        // PORTED_RVA: 0x48efa38
        public static void SetHorizontalAnchoredPosition(this ScrollRect scroll, float position, LineAnimation scrollAnimation = null)
        {
            if (scrollAnimation != null)
            {
                scrollAnimation.Stop();
            }
            scroll.StopMovement();
            Vector2 anchoredPosition = scroll.content.anchoredPosition;
            scroll.content.anchoredPosition = new Vector2(position, anchoredPosition.y);
        }
    }
}
