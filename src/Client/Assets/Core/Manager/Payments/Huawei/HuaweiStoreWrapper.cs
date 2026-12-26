// PORTED_CLASS: Assets.Core.Manager.Payments.Huawei.HuaweiStoreWrapper
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

namespace Assets.Core.Manager.Payments.Huawei
{
    public class HuaweiStoreWrapper : IStoreWrapper
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x581917c
        public string name => "huawei";

        // PORTED_RVA: 0x58191bc
        public Store instance { get; }

        // PORTED_RVA: 0x58191c4
        public HuaweiStoreWrapper(IContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x58191f4
        public ConnectionState GetStoreConnectionState()
        {
            return _context.Model.IsConnected ? ConnectionState.Connected : ConnectionState.Disconnected;
        }
    }
}
