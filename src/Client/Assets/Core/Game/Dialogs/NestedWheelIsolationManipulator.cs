// PORTED_CLASS: Assets.Core.Game.Dialogs.NestedWheelIsolationManipulator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class NestedWheelIsolationManipulator : Manipulator
    {
        private ScrollView _scrollView;

        // PORTED_RVA: 0x4d42644
        protected override void RegisterCallbacksOnTarget()
        {
            _scrollView = target as ScrollView;
            target.RegisterCallback<WheelEvent>(OnWheel);
        }

        // PORTED_RVA: 0x4d42798
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<WheelEvent>(OnWheel);
        }

        // PORTED_RVA: 0x4d42850
        private void OnWheel(WheelEvent wheelEvent)
        {
            if (CanScroll())
            {
                wheelEvent.StopPropagation();
            }
        }

        // PORTED_RVA: 0x4d42880
        private bool CanScroll()
        {
            Rect contentRect = _scrollView.contentContainer.layout;
            Rect viewportRect = _scrollView.contentViewport.layout;
            if (_scrollView.mode == ScrollViewMode.Horizontal)
            {
                return IsOverflowing(contentRect.width, viewportRect.width);
            }

            return IsOverflowing(contentRect.height, viewportRect.height);
        }

        // PORTED_RVA: 0x4d429b8
        private bool IsOverflowing(float content, float viewport)
        {
            return !float.IsInfinity(content) && !float.IsInfinity(viewport) && content > viewport;
        }

        // PORTED_RVA: 0x4d429f8
        public NestedWheelIsolationManipulator()
        {
        }
    }
}
