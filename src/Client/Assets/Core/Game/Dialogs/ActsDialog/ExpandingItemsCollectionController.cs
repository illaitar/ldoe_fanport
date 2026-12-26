// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ExpandingItemsCollectionController
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public abstract class ExpandingItemsCollectionController : ControllerBase
    {
        [SerializeField]
        private ScrollAnimation _scrollAnimation;
        [SerializeField]
        private RectTransform _visibleRect;
        private bool _waitAnimator;
        private RectTransform _rect;

        // PORTED_RVA: 0x52d8ee8
        protected void SetScrollToRect(RectTransform rect)
        {
            _rect = rect;
            _waitAnimator = true;
        }

        // PORTED_RVA: 0x52de30c
        protected void LateUpdate()
        {
            if (!_waitAnimator)
            {
                return;
            }

            _waitAnimator = false;
            Canvas.ForceUpdateCanvases();
            RunScrollAnimation(_rect.localPosition.x, _rect.rect.width, true);
        }

        // PORTED_RVA: 0x52d8748
        protected void RunScrollAnimation(float position, float width, bool immediately)
        {
            _scrollAnimation.Stop();
            _scrollAnimation.From = _scrollAnimation.ScrollRect.horizontalNormalizedPosition;
            _scrollAnimation.To = CalcNormalizedScrollPosition(position, width);
            _scrollAnimation.Play(immediately);
        }

        // PORTED_RVA: 0x52de3c4
        private float CalcNormalizedScrollPosition(float itemPosition, float itemWidth)
        {
            float visibleWidth = _visibleRect.rect.width;
            float contentWidth = _scrollAnimation.ScrollRect.content.rect.width;
            float viewportHalfDelta = _scrollAnimation.ScrollRect.viewport.sizeDelta.x * 0.5f;
            return ((itemPosition - viewportHalfDelta) - (visibleWidth - itemWidth) * 0.5f) / (contentWidth - visibleWidth);
        }

        // PORTED_RVA: 0x52d9714
        protected ExpandingItemsCollectionController()
        {
        }
    }
}
