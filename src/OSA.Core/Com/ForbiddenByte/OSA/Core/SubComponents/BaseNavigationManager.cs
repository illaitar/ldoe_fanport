// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.BaseNavigationManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    public abstract class BaseNavigationManager
    {
        private float _DurationOfLastAnimatedBringToView;
        private float _OSATimeOnLastAnimatedBringToView;
        private SelectionWatcher _SelectionWatcher;

        // PORTED_RVA: 0x9031a88
        // PORTED_RVA: 0x9031a90
        public ViewsHolderFinder ViewsHolderFinder { get; private set; }

        // PORTED_RVA: 0x9031a98
        // PORTED_RVA: 0x9031aa0
        protected IOSA Adapter { get; private set; }

        // PORTED_RVA: 0x9031aa8
        // PORTED_RVA: 0x9031ab0
        protected GameObject LastSelectedObject { get; private set; }

        protected BaseParams.NavigationParams NavParams
        {
            // PORTED_RVA: 0x9031ab8
            get => Adapter.BaseParameters.Navigation;
        }

        // PORTED_RVA: 0x9031b68
        public BaseNavigationManager(IOSA adapter)
        {
            Adapter = adapter;
            ViewsHolderFinder = CreateViewsHolderFinder();
            _SelectionWatcher = new SelectionWatcher();
            _SelectionWatcher.NewObjectSelected += SelectionWatcher_NewObjectSelected;
        }

        // PORTED_RVA: 0x9031dcc
        public virtual void OnUpdate()
        {
            _SelectionWatcher.Enabled = NavParams.Enabled;
            _SelectionWatcher.OnUpdate();
        }

        protected abstract ViewsHolderFinder CreateViewsHolderFinder();

        // PORTED_RVA: 0x9031e0c
        protected virtual GameObject GetCurrentlySelectedObject()
        {
            return EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
        }

        // PORTED_RVA: 0x9031ec8
        public virtual float GetMaxInputModuleActionsPerSecondToExpect()
        {
            if (!EventSystem.current)
                return 1f;
            if (!EventSystem.current.currentInputModule)
                return 1f;
            var standalone = EventSystem.current.currentInputModule as StandaloneInputModule;
            if (standalone)
                return standalone.inputActionsPerSecond;
            return 1f;
        }

        // PORTED_RVA: 0x9032044
        protected virtual void OnNewObjectSelected(GameObject curSelected)
        {
            var vh = ViewsHolderFinder.GetViewsHolderFromSelectedGameObject(curSelected);
            if (vh != null)
                AssureItemFullyVisible(vh.ItemIndex);
        }

        // PORTED_RVA: 0x903208c
        protected void AssureItemFullyVisible(int itemIndex)
        {
            var bp = Adapter.BaseParameters;
            float contentSpacing = bp.ContentSpacing;
            float defaultItemSize = bp.DefaultItemSize;
            float spacingFromEdge = contentSpacing + Mathf.Max(contentSpacing, defaultItemSize * 0.5f) + NavParams.AdditionalSpacingTowardsEdge;

            float duration = Mathf.Clamp01(NavParams.ScrollDuration);
            duration = Mathf.Clamp(duration, 0f, 1f / GetMaxInputModuleActionsPerSecondToExpect() - 0.05f);

            if (duration != 0f
                && Adapter.DeltaTime <= duration * 0.5f
                && Mathf.Max(0f, Adapter.Time - _OSATimeOnLastAnimatedBringToView) >= _DurationOfLastAnimatedBringToView)
            {
                _DurationOfLastAnimatedBringToView = duration;
                _OSATimeOnLastAnimatedBringToView = Adapter.Time;
                if (NavParams.Centered)
                    Adapter.SmoothScrollTo(itemIndex, duration, 0.5f, 0.5f, null, null, true);
                else
                    Adapter.SmoothBringToView(itemIndex, duration, spacingFromEdge, null, null, true);
                return;
            }

            _DurationOfLastAnimatedBringToView = 0f;
            _OSATimeOnLastAnimatedBringToView = 0f;
            if (NavParams.Centered)
                Adapter.ScrollTo(itemIndex, 0.5f, 0.5f);
            else
                Adapter.BringToView(itemIndex, spacingFromEdge);
        }

        // PORTED_RVA: 0x90325b4
        private void SelectionWatcher_NewObjectSelected(GameObject lastGO, GameObject newGO)
        {
            OnNewObjectSelected(newGO);
        }
    }
}
