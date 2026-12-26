// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.NavEvents
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    internal class NavEvents
    {
        // PORTED_RVA: 0x9038008
        // PORTED_RVA: 0x9038010
        public NavEvent Prev { get; private set; }

        // PORTED_RVA: 0x9038018
        // PORTED_RVA: 0x9038020
        public NavEvent New { get; private set; }

        // PORTED_RVA: 0x9038028
        public NavEvents()
        {
            Prev = new NavEvent();
            New = new NavEvent();
        }

        // PORTED_RVA: 0x90380ec
        public void OnNewEvent_OSANav(Selectable newSelectable, AbstractViewsHolder nextSelectableVH, NavMoveType type)
        {
            UpdateInternal(newSelectable, nextSelectableVH, false, type);
        }

        // PORTED_RVA: 0x903816c
        public void OnNewEvent_UnityBuiltinNav(Selectable newSelectable, AbstractViewsHolder nextSelectableVH, NavMoveType type)
        {
            UpdateInternal(newSelectable, nextSelectableVH, true, type);
        }

        // PORTED_RVA: 0x90380f8
        private void UpdateInternal(Selectable newSelectable, AbstractViewsHolder curSelectableVH, bool isUnityBuiltinEvent, NavMoveType type)
        {
            var prev = Prev;
            Prev = New;
            New = prev;
            New.Update(newSelectable, curSelectableVH, isUnityBuiltinEvent, type);
        }
    }
}
