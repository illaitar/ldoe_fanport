// PORTED_CLASS: Utils.UnityLoggerSilencer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public static class UnityLoggerSilencer
    {
        // PORTED_RVA: 0x9e78b7c
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void DisableUnityLogger()
        {
            global::UnityEngine.Debug.unityLogger.logEnabled = false;
        }
    }
}
