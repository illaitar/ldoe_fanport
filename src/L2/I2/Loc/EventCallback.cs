// PORTED_CLASS: I2.Loc.EventCallback
using System;
using UnityEngine;

namespace I2.Loc
{
    [Serializable]
    public class EventCallback
    {
        public MonoBehaviour Target;
        public string MethodName = string.Empty;

        // PORTED_RVA: 0x8c6ac90
        public void Execute(UnityEngine.Object Sender = null)
        {
            if (HasCallback() && Application.isPlaying)
            {
                Target.gameObject.SendMessage(MethodName, Sender, SendMessageOptions.DontRequireReceiver);
            }
        }

        // PORTED_RVA: 0x8c6ad30
        public bool HasCallback()
        {
            return Target != null && !string.IsNullOrEmpty(MethodName);
        }

        // PORTED_RVA: 0x8c6adb4
        public EventCallback()
        {
        }
    }
}
