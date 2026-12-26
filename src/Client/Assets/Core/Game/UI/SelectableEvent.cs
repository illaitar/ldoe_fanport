// PORTED_CLASS: Assets.Core.Game.UI.SelectableEvent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.Events;

namespace Assets.Core.Game.UI
{
    public class SelectableEvent : SelectableDispatcher
    {
        [SerializeField]
        private UnityEvent _onClick = new UnityEvent();

        // PORTED_RVA: 0x47fde10
        protected override void OnClick()
        {
            _onClick.Invoke();
        }

        // PORTED_RVA: 0x47fde28
        public SelectableEvent()
        {
        }
    }
}
