// PORTED_CLASS: Assets.Core.Manager.Payments.Xiaomi.XiaomiStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Xiaomi
{
    public class XiaomiStoreWrapper : IStoreWrapper
    {
        private IContext _context;

        // PORTED_RVA: 0x580cfe8
        public string name => "xiaomi";

        // PORTED_RVA: 0x580d028
        public Store instance { get; }

        // PORTED_RVA: 0x580d030
        public XiaomiStoreWrapper(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x580d060
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
