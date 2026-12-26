// PORTED_CLASS: Assets.Core.Any.UI.Carousel.CarouselContext`2
using UnityEngine;

namespace Assets.Core.Any.UI.Carousel
{
    public sealed class CarouselContext<TData, TCell>
        where TCell : CarouselCellBase<TData, TCell>
    {
        public CarouselCellInstantiatedDelegate<TData, TCell> CarouselCellInstantiated;
        public CarouselCellRefreshedDelegate<TData, TCell> CarouselCellRefreshedDelegate;
        public CarouselCellVisibilityChangedDelegate<TData, TCell> CarouselCellVisibilityChanged;

        // PORTED_RVA: 0x8125254
        public float CarouselSize { get; set; }

        // PORTED_RVA: 0x8125264
        public Vector2 CellSize { get; set; }

        // PORTED_RVA: 0x8125274
        public ScrollDirection ScrollDirection { get; set; }

        // PORTED_RVA: 0x8125284
        public CarouselContext()
        {
        }
    }
}
