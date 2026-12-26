// PORTED_CLASS: ENet.Library
using ENetCS.NativeStructs;

namespace ENet
{
    public static class Library
    {
        private static int _initCount;

        // PORTED_RVA: 0x88b03a8
        public static void Initialize()
        {
            if (_initCount == 0)
            {
                ENetCallbacks inits = default;
                int ret = Native.enet_initialize_with_callbacks(0x10301u, ref inits);
                if (ret < 0)
                {
                    throw new ENetException(ret, "Initialization failed.");
                }
            }
            _initCount++;
        }

        // PORTED_RVA: 0x88b0508
        public static void Deinitialize()
        {
            if (--_initCount == 0)
            {
                Native.enet_deinitialize();
            }
        }
    }
}
