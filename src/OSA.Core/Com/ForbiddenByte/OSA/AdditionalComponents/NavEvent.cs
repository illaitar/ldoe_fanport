// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.NavEvent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;
using Com.ForbiddenByte.OSA.Core;

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    internal class NavEvent
    {
        // PORTED_RVA: 0x90381f0
        // PORTED_RVA: 0x90381f8
        public Selectable Selectable { get; private set; }

        // PORTED_RVA: 0x9038200
        // PORTED_RVA: 0x9038208
        public int SelectableVHItemIndex { get; private set; }

        // PORTED_RVA: 0x9038210
        // PORTED_RVA: 0x9038218
        public bool IsUnityBuiltinEvent { get; private set; }

        public bool SelectableIsVH
        {
            // PORTED_RVA: 0x9038220
            get => SelectableVHItemIndex != -1;
        }

        // PORTED_RVA: 0x9038230
        // PORTED_RVA: 0x9038238
        public float UnscaledTime { get; private set; }

        // PORTED_RVA: 0x9038240
        // PORTED_RVA: 0x9038248
        public int Frame { get; private set; }

        public float ElapsedUnscaledTime
        {
            // PORTED_RVA: 0x9038250
            get => Time.unscaledTime - UnscaledTime;
        }

        // PORTED_RVA: 0x9038270
        // PORTED_RVA: 0x9038278
        public NavMoveType Type { get; private set; }

        // PORTED_RVA: 0x90380cc
        public NavEvent()
        {
            SelectableVHItemIndex = -1;
        }

        // PORTED_RVA: 0x9038178
        public void Update(Selectable newSelectable, AbstractViewsHolder curSelectableVH, bool isUnityBuiltinEvent, NavMoveType type)
        {
            Selectable = newSelectable;
            SelectableVHItemIndex = curSelectableVH == null ? -1 : curSelectableVH.ItemIndex;
            IsUnityBuiltinEvent = isUnityBuiltinEvent;
            Frame = Time.frameCount;
            UnscaledTime = Time.unscaledTime;
            Type = type;
        }

        // PORTED_RVA: 0x9038280
        public override string ToString()
        {
            return "Selectable " + Selectable +
                ", SelectableVHItemIndex " + SelectableVHItemIndex +
                ", IsUnityBuiltinEvent " + IsUnityBuiltinEvent +
                ", UnscaledTime " + UnscaledTime +
                ", Frame " + Frame +
                ", ElapsedUnscaledTime " + ElapsedUnscaledTime +
                ", Type " + Type;
        }
    }
}
