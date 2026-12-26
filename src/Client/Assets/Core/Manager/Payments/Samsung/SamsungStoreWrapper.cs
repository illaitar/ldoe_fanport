// PORTED_CLASS: Assets.Core.Manager.Payments.Samsung.SamsungStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Samsung
{
    public class SamsungStoreWrapper : IStoreWrapper
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x580dad0
        public string name => "samsung";

        // PORTED_RVA: 0x580db10
        public Store instance { get; }

        // PORTED_RVA: 0x580db18
        public SamsungStoreWrapper(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x580db48
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
