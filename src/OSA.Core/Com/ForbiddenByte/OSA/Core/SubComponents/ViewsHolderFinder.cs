// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.ViewsHolderFinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public abstract class ViewsHolderFinder
    {
        // PORTED_RVA: 0x9032f64
        // PORTED_RVA: 0x9032f6c
        protected IOSA Adapter { get; private set; }

        protected BaseParams.NavigationParams NavParams
        {
            // PORTED_RVA: 0x9032f74
            get => Adapter.BaseParameters.Navigation;
        }

        // PORTED_RVA: 0x9033024
        public ViewsHolderFinder(IOSA adapter)
        {
            Adapter = adapter;
        }

        // PORTED_RVA: 0x9033054
        public virtual AbstractViewsHolder GetViewsHolderFromSelectedGameObject(GameObject curSelected)
        {
            int maxDepth = NavParams.MaxSearchDepthForViewsHolder;
            Transform cur = curSelected.transform;
            int depth = 0;
            while (cur && depth <= maxDepth)
            {
                var vh = GetViewsHolderFromRoot(cur as RectTransform);
                if (vh != null)
                    return vh;
                cur = cur.parent;
                depth++;
            }
            return null;
        }

        protected abstract AbstractViewsHolder GetViewsHolderFromRoot(RectTransform root);
    }
}
