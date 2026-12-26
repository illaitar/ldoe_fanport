// PORTED_CLASS: Assets.Core.Manager.Payments.Xsolla.XsollaStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Xsolla
{
    public class XsollaStoreWrapper : IStoreWrapper
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x580c6cc
        public string name => "xsolla";

        // PORTED_RVA: 0x580c70c
        public Store instance { get; }

        // PORTED_RVA: 0x580c714
        public XsollaStoreWrapper(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x580c744
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
