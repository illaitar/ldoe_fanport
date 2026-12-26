// PORTED_CLASS: Assets.Core.Manager.Payments.Yokassa.YookassaStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Yokassa
{
    public class YookassaStoreWrapper : IStoreWrapper
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x580c470
        public string name => "yookassa";

        // PORTED_RVA: 0x580c4b0
        public Store instance { get; }

        // PORTED_RVA: 0x580c4b8
        public YookassaStoreWrapper(IContext context)
        {
            _context = context;
            instance = new YookassaStore(context);
        }

        // PORTED_RVA: 0x580c540
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
