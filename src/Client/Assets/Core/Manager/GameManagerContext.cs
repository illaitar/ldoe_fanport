using System;
using System.Collections.Generic;
using Assets.Core.Ecs.Engine;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Manager.ConnectionInitializers;
using Assets.Core.Manager.Notifications;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Assets.Core.Sync.Controllers;
using Client.Auth.Analytics;
using Client.Auth.Session;
using Client.Auth.Storage.UidAuth;
using Client.LdoeKeyStore;
using Client.Models.References;
using Extensions;
using LdoeClient.Models;

namespace Assets.Core.Manager
{
    public class GameManagerContext : IGameManagerContext
    {
        public IDictionary<string, object> BaseRawData { get; set; }
        public ConnectionInfo ConnectionInfo { get; set; }
        public ISyncCheckerModel SyncChecker { get; }
        public float HostConnectionDelay { get; set; }
        public InputModel InputModel { get; } = new InputModel();
        public References References { get; set; }
        public IGameSessionSource GameSessionManager { get; }
        public SyncGameManager SyncGameManager { get; set; }
        public INotificationsManager NotificationsManager { get; set; }
        public MaintainanceDetector MaintainanceDetector { get; set; }
        public ITsNow TsNow { get; } = CreateTsNow();
        public IDictionary<string, object> PlayerMigratedData { get; set; }
        public IDictionary<string, object> PlayerLoadedData { get; set; }
        public IEngine Engine { get; set; }
        public EntityContext EntityContext { get; set; }
        public ConnectionParams ConnectionParams { get; set; }
        public IViewContext ViewContext { get; set; }
        public IAppClientInfo AppClientInfo { get; } = new AppClientInfo();
        public IKeyStoreWrapper KeyStore { get; set; }
        public IUidAuthAnalytics UidAuthAnalytics { get; set; }
        public IAuthAnalytics AuthAnalytics { get; set; }

        public GameManagerContext(ISyncCheckerModel syncCheckerModel, IGameSessionSource gameSessionManager)
        {
            SyncChecker = syncCheckerModel;
            GameSessionManager = gameSessionManager;
        }

        private static ITsNow CreateTsNow()
        {
            return new TsNow(DateTime.UtcNow.TotalSeconds(), double.PositiveInfinity);
        }
    }
}
