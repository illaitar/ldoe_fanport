// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.CellViewsHolder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView
{
    public abstract class CellViewsHolder : AbstractViewsHolder
    {
        public RectTransform views;
        public LayoutElement rootLayoutElement;

        // PORTED_RVA: 0x902921c
        public override void CollectViews()
        {
            views = GetViews();
            if (views == root)
                throw new OSAException("CellViewsHolder: views == root not allowed: you should have a child of root that holds all the views, as the root should always be enabled for layouting purposes");

            rootLayoutElement = root.GetComponent<LayoutElement>();
            if (!rootLayoutElement)
                throw new OSAException("CellViewsHolder: no LayoutElement found on the root: you should add one to configure how the cell's parent LayoutGroup should position/size it");
        }

        // PORTED_RVA: 0x902937c
        public override void MarkForRebuild()
        {
            base.MarkForRebuild();
            if (views)
                LayoutRebuilder.MarkLayoutForRebuild(views);
        }

        // PORTED_RVA: 0x90294c4
        protected virtual RectTransform GetViews()
        {
            var viewsTR = root.Find("Views") as RectTransform;
            if (!viewsTR)
                throw new OSAException("Override " + typeof(CellViewsHolder).Name + ".GetViews() and provide your own path to the child containing the views. For more info, check the Grid example scene");

            return viewsTR;
        }

        // PORTED_RVA: 0x9029638
        protected CellViewsHolder()
        {
        }
    }
}
