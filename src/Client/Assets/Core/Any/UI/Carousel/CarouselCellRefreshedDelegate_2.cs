// PORTED_CLASS: Assets.Core.Any.UI.Carousel.CarouselCellRefreshedDelegate`2
namespace Assets.Core.Any.UI.Carousel
{
    public delegate void CarouselCellRefreshedDelegate<TData, TCell>(TCell cell, TData data) where TCell : global::Assets.Core.Any.UI.Carousel.CarouselCellBase<TData, TCell>;
}
