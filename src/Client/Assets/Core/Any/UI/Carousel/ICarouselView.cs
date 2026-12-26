// PORTED_CLASS: Assets.Core.Any.UI.Carousel.ICarouselView
namespace Assets.Core.Any.UI.Carousel
{
    public interface ICarouselView
    {
        public delegate void CarouselDataChangedDelegate();

        global::Assets.Core.Any.UI.Carousel.ActiveCellChangedDelegate ActiveCellChanged { get; set; }
        global::Assets.Core.Any.UI.Carousel.ICarouselView.CarouselDataChangedDelegate DataChanged { get; set; }
        int DataCount { get; }
        bool IsScrolling { get; }
        bool IsAutoScrolling { get; }
        bool IsDragging { get; }
        bool Draggable { get; }
        int ActiveCellIndex { get; }
        global::Assets.Core.Any.UI.ScrollDirection ScrollDirection { get; }
        void ScrollToBefore(float duration, global::Assets.Core.Any.UI.Ease easeType, global::System.Action onComplete = default);
        void ScrollToAfter(float duration, global::Assets.Core.Any.UI.Ease easeType, global::System.Action onComplete = default);
        void ScrollTo(float position, float duration, global::Assets.Core.Any.UI.Ease easeType, global::System.Action onComplete = default);
        void InstantScrollTo(float position);
    }
}
