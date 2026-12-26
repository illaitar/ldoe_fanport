// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.IndexedQuestInputEventsInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Battle.InputModule;
using UnityEngine.EventSystems;

namespace Assets.Core.Models.QuestsNew.View
{
    public class IndexedQuestInputEventsInfo
    {
        private readonly EventsInfo _eventsInfo;
        private readonly int _zeroBasedIndex;

        // PORTED_RVA: 0x5c63270
        // PORTED_RVA: 0x5c63320
        public event Action<int> ButtonUp;

        // PORTED_RVA: 0x5c633d0
        public IndexedQuestInputEventsInfo(EventsInfo inputSourceEventsInfo, int zeroBasedIndex)
        {
            _eventsInfo = inputSourceEventsInfo;
            _zeroBasedIndex = zeroBasedIndex;
        }

        // PORTED_RVA: 0x5c6340c
        public void Attach()
        {
            _eventsInfo.ButtonUpEventSource.Callback += OnButtonUp;
        }

        // PORTED_RVA: 0x5c6349c
        public void Detach()
        {
            _eventsInfo.ButtonUpEventSource.Callback -= OnButtonUp;
        }

        // PORTED_RVA: 0x5c6352c
        private void OnButtonUp(PointerEventData eventData)
        {
            ButtonUp?.Invoke(_zeroBasedIndex);
        }
    }
}
