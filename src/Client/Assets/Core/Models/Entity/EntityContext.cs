// PORTED_CLASS: Assets.Core.Models.Entity.EntityContext
using System.Collections.Generic;
using Assets.Core.Ecs.Engine;
using Assets.Core.Game.Battle.ScenarioBehaviourTree;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.ConnectionInitializers;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.GlobalTimers;
using Assets.Core.Models.Producers;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocalTimers;
using Assets.Core.Models.Users.LocationObject;
using Client.Auth.Session;
using Client.Models.References;
using Core.Sync.ViewDescriptions;
using Framework.Legacy.Core.Now;
using LdoeClient.Controllers;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Entity
{
    public class EntityContext : IEntityContext, IIndexedCollectionContext
    {
        private global::Assets.Core.Models.Arguments.Arguments _arguments;
        private readonly PlayersManager _playersManager;

        // PORTED_RVA: 0x5ddcd10
        // PORTED_RVA: 0x5ddcd18
        public bool GameLoaded { get; private set; }

        // PORTED_RVA: 0x5ddcd20
        public TransactionManager TransactionManager { get; }

        // PORTED_RVA: 0x5ddcd28
        public ConnectionInfo ConnectionInfo { get; }

        // PORTED_RVA: 0x5ddcd30
        public References References { get; }

        // PORTED_RVA: 0x5ddcd38
        public AnalyticsManager AnalyticsManager { get; }

        // PORTED_RVA: 0x5ddcd40
        public Player Player => _playersManager.Self;

        // PORTED_RVA: 0x5ddcd58
        public GameManagerModelView ModelView { get; }

        // PORTED_RVA: 0x5ddcd60
        public ViewDescriptions ViewDescriptions { get; }

        // PORTED_RVA: 0x5ddcd68
        public ITsNow TsNow { get; }

        // PORTED_RVA: 0x5ddcd70
        public double SessionStartTs { get; }

        // PORTED_RVA: 0x5ddcd78
        public IGameSessionSource GameSessionManager { get; }

        // PORTED_RVA: 0x5ddcd80
        public ISyncContext SyncContext { get; }

        // PORTED_RVA: 0x5ddcd88
        public IEngine Engine { get; }

        // PORTED_RVA: 0x5ddcd90
        public LoadManager LoadManager { get; }

        // PORTED_RVA: 0x5ddcd98
        // PORTED_RVA: 0x5ddcda0
        public BattleContext BattleContext { get; private set; }

        // PORTED_RVA: 0x5ddcda8
        public TutorialScenarioModelView TutorialScenarioModelView { get; }

        // PORTED_RVA: 0x5ddcdb0
        public GlobalTimersModelView GlobalTimersModelView { get; }

        // PORTED_RVA: 0x5ddcdb8
        public LocalTimersStorage LocalTimersStorage => _playersManager.Self.LocalTimersStorage;

        // PORTED_RVA: 0x5ddcddc
        // PORTED_RVA: 0x5ddcde4
        public LocalCommandController LocalCommandController { get; private set; }

        // PORTED_RVA: 0x5ddcdec
        // PORTED_RVA: 0x5ddcdf4
        public ProducerManager ProducerManager { get; set; }

        // PORTED_RVA: 0x5ddcdfc
        // PORTED_RVA: 0x5ddce04
        public ProducerScopes ProducerScopes { get; set; }

        // PORTED_RVA: 0x5ddce0c
        public LocationsManager LocationsManager { get; }

        // PORTED_RVA: 0x5ddce14
        public ISyncModels SyncModels { get; }

        // PORTED_RVA: 0x5ddce1c
        public INow SyncUserNow { get; }

        // PORTED_RVA: 0x5ddce24
        public ISaveProvider SaveProvider { get; }

        // PORTED_RVA: 0x5dda5fc
        public IArguments Arguments
        {
            get
            {
                if (_arguments == null)
                {
                    _arguments = new global::Assets.Core.Models.Arguments.Arguments();
                    _arguments.AddEntity("player", _playersManager.Self);
                }
                return _arguments;
            }
        }

        // PORTED_RVA: 0x5ddce2c
        public IEnumerable<LocationModel> ExistLocations => LocationsManager.GlobalMap.ExistLocations;

        // PORTED_RVA: 0x5ddce50
        public LocationModel Location => LocationsManager.Current;

        // PORTED_RVA: 0x5ddce68
        public GlobalMapModel GlobalMap => LocationsManager.GlobalMap;

        // PORTED_RVA: 0x5ddce80
        public EntityContext(
            TransactionManager transactionManager,
            ConnectionInfo connectionInfo,
            PlayersManager playersManager,
            References references,
            AnalyticsManager analyticsManager,
            GameManagerModelView modelView,
            ITsNow tsNow,
            LocationsManager locationsManager,
            ISyncModels syncModels,
            INow syncUserNow,
            ViewDescriptions viewDescriptions,
            ISyncContext syncContext,
            IEngine engine,
            LoadManager loadManager,
            LocalCommandController localCommandController,
            CryptoManager cryptoManager,
            IGameSessionSource gameSessionManager)
        {
            LocationsManager = locationsManager;
            ViewDescriptions = viewDescriptions;
            _playersManager = playersManager;
            TransactionManager = transactionManager;
            ConnectionInfo = connectionInfo;
            References = references;
            AnalyticsManager = analyticsManager;
            ModelView = modelView;
            TsNow = tsNow;
            SessionStartTs = tsNow.Now;
            SyncModels = syncModels;
            SyncUserNow = syncUserNow;
            GameSessionManager = gameSessionManager;
            SyncContext = syncContext;
            Engine = engine;
            LoadManager = loadManager;
            LocalCommandController = localCommandController;
            TutorialScenarioModelView = new TutorialScenarioModelView(this);
            GlobalTimersModelView = new GlobalTimersModelView(this);
            SaveProvider = new CryptoManagerSaveProvider(cryptoManager);
            if (locationsManager != null)
            {
                LocationsManager.OnLocationChanged += UpdateArguments;
            }
            if (_playersManager != null)
            {
                _playersManager.OnPlayerCharacterChanged += UpdateArguments;
            }
        }

        // PORTED_RVA: 0x5ddd204
        private void UpdateArguments()
        {
            Arguments.Set<IEntity>("character", _playersManager.Self.Character);
            _arguments.Set<IEntity>("location", LocationsManager.Current);
            BattleContext = new BattleContext(
                _playersManager.Self,
                SyncContext,
                LocationsManager.Current,
                References,
                AnalyticsManager,
                TsNow,
                ModelView,
                Engine,
                SyncUserNow,
                LocationsManager);
        }

        // PORTED_RVA: 0x5ddd42c
        public EntityContext(GameManagerModelView modelView, IGameSessionSource gameSessionManager = null)
        {
            ModelView = modelView;
            GameSessionManager = gameSessionManager;
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
        }

        // PORTED_RVA: 0x5ddd4c8
        public void SetGameLoaded(bool isLoaded)
        {
            GameLoaded = isLoaded;
        }
    }
}
