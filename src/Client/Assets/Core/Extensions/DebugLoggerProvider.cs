// PORTED_CLASS: Assets.Core.Extensions.DebugLoggerProvider
namespace Assets.Core.Extensions
{
    public static class DebugLoggerProvider
    {
        // PORTED_RVA: 0x5b5c5f0
        public static global::Assets.Core.Extensions.IDebugLogger GetLogger(string name)
        {
            return null;
        }

        // PORTED_RVA: 0x5b5c5f8
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
        }
    }
}
