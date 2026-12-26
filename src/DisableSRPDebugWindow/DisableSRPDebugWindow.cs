// PORTED_CLASS: Client.Utils.RenderingDebug.DisableSRPDebugWindow
using UnityEngine;
using UnityEngine.Rendering;

namespace Client.Utils.RenderingDebug
{
    internal static class DisableSRPDebugWindow
    {
        // PORTED_RVA: 0x60974b0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Disable()
        {
            DebugManager.instance.enableRuntimeUI = false;
        }
    }
}
