// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.List.ListViewsHolderFinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.SubComponents.List
{
    public class ListViewsHolderFinder : ViewsHolderFinder
    {
        // PORTED_RVA: 0x9033164
        public ListViewsHolderFinder(IOSA adapter) : base(adapter)
        {
        }

        // PORTED_RVA: 0x9033194
        protected override AbstractViewsHolder GetViewsHolderFromRoot(RectTransform root)
        {
            return Adapter.GetBaseItemViewsHolderIfVisible(root);
        }
    }
}
