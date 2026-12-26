// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.GridNavigationManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Com.ForbiddenByte.OSA.CustomAdapters.GridView;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public class GridNavigationManager<TParams, TCellViewsHolder> : NavigationManager<TParams, CellGroupViewsHolder<TCellViewsHolder>>
        where TParams : GridParams
        where TCellViewsHolder : CellViewsHolder, new()
    {
        protected GridAdapter<TParams, TCellViewsHolder> GridAdapter
        {
            // PORTED_RVA: 0x6c0d990
            get => Adapter as GridAdapter<TParams, TCellViewsHolder>;
        }

        // PORTED_RVA: 0x6c0da14
        public GridNavigationManager(GridAdapter<TParams, TCellViewsHolder> gridAdapter) : base(gridAdapter)
        {
        }

        // PORTED_RVA: 0x6c0da24
        protected override ViewsHolderFinder CreateViewsHolderFinder()
        {
            return new GridViewsHolderFinder<TParams, TCellViewsHolder>(GridAdapter);
        }
    }
}
