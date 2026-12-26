// PORTED_CLASS: DigitalOpus.MB.Core.MB2_Log
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB2_Log
    {
        // PORTED_RVA: 0x8cde354
        public static string LogDebug(string msg, params object[] args)
        {
            string formatted = string.Format(msg, args);
            string text = string.Format("f={0} DEBUG {1}", Time.frameCount, formatted);
            Debug.Log(text);
            return text;
        }

        // PORTED_RVA: 0x8cde434
        public MB2_Log()
        {
        }
    }
}
