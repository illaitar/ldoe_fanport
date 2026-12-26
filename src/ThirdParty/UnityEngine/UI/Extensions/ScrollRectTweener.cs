// PORTED_CLASS: UnityEngine.UI.Extensions.ScrollRectTweener
using System;
using System.Collections;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu("UI/Extensions/ScrollRectTweener")]
    public class ScrollRectTweener : MonoBehaviour, IDragHandler, IEventSystemHandler
    {
        private ScrollRect scrollRect;

        private Vector2 startPos;

        private Vector2 targetPos;

        private bool wasHorizontal;

        private bool wasVertical;

        public float moveSpeed = 5000f;

        public bool disableDragWhileTweening;

        // PORTED_RVA: 0x957ae18
        private void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
            wasHorizontal = scrollRect.horizontal;
            wasVertical = scrollRect.vertical;
        }

        // PORTED_RVA: 0x957ae8c
        public void ScrollHorizontal(float normalizedX)
        {
            Scroll(new Vector2(normalizedX, scrollRect.verticalNormalizedPosition));
        }

        // PORTED_RVA: 0x957af14
        public void ScrollHorizontal(float normalizedX, float duration)
        {
            Scroll(new Vector2(normalizedX, scrollRect.verticalNormalizedPosition), duration);
        }

        // PORTED_RVA: 0x957afcc
        public void ScrollVertical(float normalizedY)
        {
            Scroll(new Vector2(scrollRect.horizontalNormalizedPosition, normalizedY));
        }

        // PORTED_RVA: 0x957b01c
        public void ScrollVertical(float normalizedY, float duration)
        {
            Scroll(new Vector2(scrollRect.horizontalNormalizedPosition, normalizedY), duration);
        }

        // PORTED_RVA: 0x957aee0
        public void Scroll(Vector2 normalizedPos)
        {
            Scroll(normalizedPos, GetScrollDuration(normalizedPos));
        }

        // PORTED_RVA: 0x957b05c
        private float GetScrollDuration(Vector2 normalizedPos)
        {
            Vector2 currentPos = GetCurrentPos();
            return Vector2.Distance(DeNormalize(currentPos), DeNormalize(normalizedPos)) / moveSpeed;
        }

        // PORTED_RVA: 0x957b158
        private Vector2 DeNormalize(Vector2 normalizedPos)
        {
            return new Vector2(normalizedPos.x * scrollRect.content.rect.width, normalizedPos.y * scrollRect.content.rect.height);
        }

        // PORTED_RVA: 0x957b110
        private Vector2 GetCurrentPos()
        {
            return new Vector2(scrollRect.horizontalNormalizedPosition, scrollRect.verticalNormalizedPosition);
        }

        // PORTED_RVA: 0x957af58
        public void Scroll(Vector2 normalizedPos, float duration)
        {
            startPos = GetCurrentPos();
            targetPos = normalizedPos;
            if (disableDragWhileTweening)
            {
                LockScrollability();
            }
            StopAllCoroutines();
            StartCoroutine(DoMove(duration));
        }

        // PORTED_RVA: 0x957b218
        // PORTED_RVA: 0x957b294
        // PORTED_RVA: 0x957b380
        // PORTED_RVA: 0x957b384
        // PORTED_RVA: 0x957b4b8
        // PORTED_RVA: 0x957b4c0
        // PORTED_RVA: 0x957b4f8
        private IEnumerator DoMove(float duration)
        {
            if (duration < 0.05f)
            {
                yield break;
            }
            Vector2 posOffset = targetPos - startPos;
            float currentTime = 0f;
            while (currentTime < duration)
            {
                currentTime += Time.deltaTime;
                scrollRect.normalizedPosition = EaseVector(currentTime, startPos, posOffset, duration);
                yield return null;
            }
            scrollRect.normalizedPosition = targetPos;
            if (disableDragWhileTweening)
            {
                RestoreScrollability();
            }
        }

        // PORTED_RVA: 0x957b2bc
        public Vector2 EaseVector(float currentTime, Vector2 startValue, Vector2 changeInValue, float duration)
        {
            return startValue + changeInValue * Mathf.Sin(currentTime / duration * ((float)Math.PI / 2f));
        }

        // PORTED_RVA: 0x957b30c
        public void OnDrag(PointerEventData eventData)
        {
            if (!disableDragWhileTweening)
            {
                StopScroll();
            }
        }

        // PORTED_RVA: 0x957b31c
        private void StopScroll()
        {
            StopAllCoroutines();
            if (disableDragWhileTweening)
            {
                RestoreScrollability();
            }
        }

        // PORTED_RVA: 0x957b200
        private void LockScrollability()
        {
            scrollRect.horizontal = false;
            scrollRect.vertical = false;
        }

        // PORTED_RVA: 0x957b350
        private void RestoreScrollability()
        {
            scrollRect.horizontal = wasHorizontal;
            scrollRect.vertical = wasVertical;
        }

        // PORTED_RVA: 0x957b36c
        public ScrollRectTweener()
        {
        }
    }
}
