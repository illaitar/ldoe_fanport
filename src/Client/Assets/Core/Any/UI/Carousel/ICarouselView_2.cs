// PORTED_CLASS: Assets.Core.Any.UI.Carousel.ICarouselView`2
namespace Assets.Core.Any.UI.Carousel
{
    public interface ICarouselView<TData, TCell> : global::Assets.Core.Any.UI.Carousel.ICarouselView where TCell : global::Assets.Core.Any.UI.Carousel.CarouselCellBase<TData, TCell>
    {
        global::Assets.Core.Any.UI.Carousel.CarouselCellInstantiatedDelegate<TData, TCell> CarouselCellInstantiated { get; set; }
        global::Assets.Core.Any.UI.Carousel.CarouselCellRefreshedDelegate<TData, TCell> CarouselCellRefreshed { get; set; }
        global::Assets.Core.Any.UI.Carousel.CarouselCellVisibilityChangedDelegate<TData, TCell> CarouselCellVisibilityChanged { get; set; }
        void Setup(global::System.Collections.Generic.IList<TData> dataList);
    }
}
