// PORTED_CLASS: Assets.Core.Game.UI.State.StateUnityEvent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [RequireComponent(typeof(StateUnityEventComponent))]
    public class StateUnityEvent : StateElement<StateUnityEventComponent, StateUnityEventInfo>
    {
        // PORTED_RVA: 0x4805eb0
        private void Reset()
        {
            Target = GetComponent<StateUnityEventComponent>();
        }

        // PORTED_RVA: 0x4805f14
        public StateUnityEvent()
        {
        }
    }
}
