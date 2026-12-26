// PORTED_CLASS: Assets.Core.Manager.Payments.Rustore.RustoreStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Rustore
{
    public class RustoreStoreWrapper : IStoreWrapper
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x580e514
        public string name => "rustore_v2";

        // PORTED_RVA: 0x580e554
        public Store instance { get; }

        // PORTED_RVA: 0x580e55c
        public RustoreStoreWrapper(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x580e58c
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
