// PORTED_CLASS: Assets.Core.Game.UI.State.StateUnityEventComponent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateUnityEventComponent : MonoBehaviour
    {
        private UnityEvent _serializedUnityEvent;

        // PORTED_RVA: 0x4805f5c
        // PORTED_RVA: 0x4805f64
        public UnityEvent SerializedUnityEvent
        {
            get => _serializedUnityEvent;
            set => _serializedUnityEvent = value;
        }

        // PORTED_RVA: 0x4805f6c
        public StateUnityEventComponent()
        {
        }
    }
}
