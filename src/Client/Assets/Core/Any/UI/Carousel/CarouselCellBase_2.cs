// PORTED_CLASS: Assets.Core.Any.UI.Carousel.CarouselCellBase`2
using Assets.Core.Any.UI.Scroll;
using UnityEngine;

namespace Assets.Core.Any.UI.Carousel
{
    public abstract class CarouselCellBase<TData, TCell> : BaseScrollCell<TData, CarouselContext<TData, TCell>>
        where TCell : CarouselCellBase<TData, TCell>
    {
        protected abstract void Refresh(TData itemData);

        // PORTED_RVA: 0x8123cdc
        protected virtual void OnVisibilityChanged(bool visibility)
        {
        }

        // PORTED_RVA: 0x8123ce0
        protected virtual void OnInitialized()
        {
        }

        // PORTED_RVA: 0x8123ce4
        protected virtual void OnPositionUpdated(float position)
        {
        }

        // PORTED_RVA: 0x8123ce8
        public override void UpdateContent(TData itemData)
        {
            Refresh(itemData);
            Context.CarouselCellRefreshedDelegate?.Invoke((TCell)this, itemData);
        }

        // PORTED_RVA: 0x8123d94
        public override void SetVisible(bool visibility)
        {
            if (gameObject.activeSelf == visibility)
            {
                return;
            }
            gameObject.SetActive(visibility);
            OnVisibilityChanged(visibility);
            Context.CarouselCellVisibilityChanged?.Invoke((TCell)this, visibility);
        }

        // PORTED_RVA: 0x8123e8c
        public override void Initialize()
        {
            RectTransform rectTransform = (RectTransform)transform;
            Vector2 anchorMin = rectTransform.anchorMin;
            Vector2 anchorMax = rectTransform.anchorMax;
            Vector2 pivot = rectTransform.pivot;
            Vector2 center = Vector2.one * 0.5f;
            rectTransform.anchorMin = center;
            rectTransform.anchorMax = center;
            rectTransform.pivot = center;
            rectTransform.sizeDelta = Context.CellSize;
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.pivot = pivot;
            OnInitialized();
            Context.CarouselCellInstantiated?.Invoke((TCell)this);
        }

        // PORTED_RVA: 0x8124114
        public override void UpdatePosition(float position)
        {
            Vector3 localPosition = transform.localPosition;
            float size = Context.CarouselSize;
            if (Context.ScrollDirection == ScrollDirection.Horizontal)
            {
                localPosition.x = Mathf.Lerp(-size, size, position);
            }
            else
            {
                localPosition.y = Mathf.Lerp(size, -size, position);
            }
            transform.localPosition = localPosition;
            OnPositionUpdated(position);
        }

        // PORTED_RVA: 0x81241f0
        protected CarouselCellBase()
        {
        }
    }
}
