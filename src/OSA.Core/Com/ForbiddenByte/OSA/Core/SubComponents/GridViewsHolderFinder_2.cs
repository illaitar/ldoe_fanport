// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.GridViewsHolderFinder`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using Com.ForbiddenByte.OSA.CustomAdapters.GridView;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public class GridViewsHolderFinder<TParams, TCellViewsHolder> : ViewsHolderFinder
        where TParams : GridParams
        where TCellViewsHolder : CellViewsHolder, new()
    {
        private readonly GridAdapter<TParams, TCellViewsHolder> _GridAdapter;

        protected GridAdapter<TParams, TCellViewsHolder> GridAdapter
        {
            // PORTED_RVA: 0x6c0daa0
            get => _GridAdapter;
        }

        // PORTED_RVA: 0x6c0daa8
        public GridViewsHolderFinder(GridAdapter<TParams, TCellViewsHolder> gridAdapter) : base(gridAdapter)
        {
            _GridAdapter = gridAdapter;
        }

        // PORTED_RVA: 0x6c0dad8
        protected override AbstractViewsHolder GetViewsHolderFromRoot(RectTransform root)
        {
            return _GridAdapter.GetCellViewsHolderIfVisible(root);
        }
    }
}
