// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.NavigationManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public abstract class NavigationManager<TParams, TItemViewsHolder> : BaseNavigationManager
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        protected new OSA<TParams, TItemViewsHolder> Adapter
        {
            // PORTED_RVA: 0x75bc700
            get => base.Adapter as OSA<TParams, TItemViewsHolder>;
        }

        // PORTED_RVA: 0x75bc76c
        public NavigationManager(OSA<TParams, TItemViewsHolder> adapter) : base(adapter)
        {
        }
    }
}
