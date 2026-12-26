using Assets.Core.Sync.Controllers;
using LdoeClient.Models;

namespace Assets.Core.Manager
{
    public class SyncContext : ISyncContext
    {
        private readonly GameManager _manager;

        public ISyncCheckerModel SyncCheckerModel => _manager.SyncChecker;
        public SyncGameManager SyncGameManager => _manager.SyncGameManager;
        public RequestManager RequestManager => _manager.RequestManager;

        public SyncContext(GameManager manager)
        {
            _manager = manager;
        }
    }
}
