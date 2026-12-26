// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.List.ListNavigationManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core.SubComponents.List
{
    public class ListNavigationManager<TParams, TItemViewsHolder> : NavigationManager<TParams, TItemViewsHolder>
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        // PORTED_RVA: 0x6f3affc
        public ListNavigationManager(OSA<TParams, TItemViewsHolder> adapter) : base(adapter)
        {
        }

        // PORTED_RVA: 0x6f3b00c
        protected override ViewsHolderFinder CreateViewsHolderFinder()
        {
            return new ListViewsHolderFinder(Adapter);
        }
    }
}
