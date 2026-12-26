// PORTED_CLASS: Assets.Core.Game.Battle.Touch.InputCanceledPointerEventData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Touch
{
    public sealed class InputCanceledPointerEventData : PointerEventData
    {
        // PORTED_RVA: 0x4a6a8d4
        public InputCanceledPointerEventData(EventSystem eventSystem)
            : base(eventSystem)
        {
        }
    }
}
