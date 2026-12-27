// DISABLED_SCOPE: Sync network status controller (offline mode active connection, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Controllers.Ui
{
    public class NetworkStatusController : global::LdoeClient.Controllers.Controller
    {
        private readonly global::Assets.Core.Manager.BtlConnectManager.IBtlConnection _btlConnection;
        private bool _isActiveConnection;

        public bool IsActiveConnection => _isActiveConnection;

        public NetworkStatusController(global::Assets.Core.Manager.BtlConnectManager.IBtlConnection btlConnection)
        {
            _btlConnection = btlConnection;
            _isActiveConnection = true;
        }

        private void OnOpened()
        {
            CallChangeConnection(true);
        }

        private void OnUserConnectLosted(string reason)
        {
            CallChangeConnection(true);
        }

        private void OnDisconnected()
        {
            CallChangeConnection(true);
        }

        private void CallChangeConnection(bool isActiveConnection)
        {
            _isActiveConnection = isActiveConnection;
        }

        public override void Activate()
        {
            _isActiveConnection = true;
        }

        public override void Deactivate()
        {
        }
    }
}
