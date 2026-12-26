// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.NativeReturnInterceptor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public static class NativeReturnInterceptor
    {
        private static global::System.Func<bool> _handler;

        // PORTED_RVA: 0x4a9a028
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _handler = null;
        }

        // PORTED_RVA: 0x4a9a07c
        public static void Register(global::System.Func<bool> handler)
        {
            _handler = handler;
        }

        // PORTED_RVA: 0x4a9a0d4
        public static void Unregister(global::System.Func<bool> handler)
        {
            if (_handler == handler)
            {
                _handler = null;
            }
        }

        // PORTED_RVA: 0x4a9a154
        public static bool TryIntercept()
        {
            return _handler != null && _handler();
        }
    }
}
