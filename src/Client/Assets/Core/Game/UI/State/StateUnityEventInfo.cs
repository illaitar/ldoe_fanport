// PORTED_CLASS: Assets.Core.Game.UI.State.StateUnityEventInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateUnityEventInfo : StateInfo<StateUnityEventComponent>
    {
        [SerializeField]
        private UnityEvent _event;

        // PORTED_RVA: 0x4805f74
        public override void Apply(StateUnityEventComponent target)
        {
            target.SerializedUnityEvent = _event;
            _event?.Invoke();
        }

        // PORTED_RVA: 0x4805fb4
        public override void Take(StateUnityEventComponent target)
        {
            _event = target.SerializedUnityEvent;
        }

        // PORTED_RVA: 0x4805fcc
        public StateUnityEventInfo()
        {
        }
    }
}
