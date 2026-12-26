using global::Assets.Core.Extensions;
using global::Extensions;

namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class EngineInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private static int _countLoad;

        public override string StepId => "engine_init";
        public override string StepDescription => "Инициализируем игру (все менеджеры)";

        public EngineInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.StartCoroutine(LoadCoroutine());
        }

        private global::System.Collections.IEnumerator LoadCoroutine()
        {
            yield return WaitGC();

            _context.Engine = new global::Assets.Core.Ecs.Engine.Engine();
            _context.EntityContext = new global::Assets.Core.Models.Entity.EntityContext(
                _manager.TransactionManager,
                _manager.ConnectionInfo,
                _manager.PlayersManager,
                _manager.References,
                _manager.AnalyticsManager,
                _manager.ModelView,
                _manager.TsNow,
                _manager.LocationsManager,
                _manager.SyncGameManager.Models,
                _manager.SyncGameManager.UserNow,
                _manager.ViewDescriptions,
                _manager.SyncContext,
                _context.Engine,
                _manager.LoadManager,
                _manager.LocalCommandModelController,
                _manager.CryptoManager,
                _manager.GameSessionManager);

            _manager.InitializeProducerManager();
            _context.ViewContext = new global::Assets.Core.Manager.ViewContext(
                _manager.EntityContext,
                _manager.SoundManager,
                _manager.CacheManager,
                _manager.DayNightTimeManager,
                _manager.GameSceneManager);

            global::Models.Model.Tag.ITagDescription tagDescription = _manager.SyncGameManager.Models.TagDescription;
            global::System.Collections.Generic.IDictionary<string, object> playerNode = _context.PlayerMigratedData.TryGetNode("player");
            global::Assets.Core.Models.Users.Player player = new global::Assets.Core.Models.Users.Player(
                _manager.EntityContext,
                _manager.TsNow,
                playerNode,
                tagDescription);
            _manager.PlayersManager.SetPlayer(player);
            _manager.ModelView.Init(_manager);
            player.Init();
            player.SetApplicationVersion(_manager.ApplicationVersion);

            yield return _manager.AnalyticsManager.Init(_manager, _context.PlayerMigratedData.TryGetNode("analytics"));

            _context.PlayerMigratedData.Remove("analytics");
            yield return WaitGC();

            yield return _manager.PlayersManager.Init(_manager, playerNode).WaitByRoutine();

            _context.PlayerMigratedData.Remove("player");
            yield return WaitGC();

            _manager.LocationsManager.Init(_manager, _context.PlayerMigratedData.TryGetNode("locations"));
            _context.PlayerMigratedData.Remove("locations");
            yield return WaitGC();

            _manager.Engine.Add(_context.EntityContext.TutorialScenarioModelView.System);
            _context.EntityContext.TutorialScenarioModelView.Attach();
            _context.EntityContext.GlobalTimersModelView.Init();
            _manager.PlayersManager.Self.InitParts(_manager.Engine);
            _manager.CryptoManager.SetSaveManagers();
            _manager.CacheManager.Init(_manager);
            _manager.TransactionManager.Init(_manager);
            yield return WaitGC();

            _manager.DialogsManager.Init(_manager);
            yield return _manager.DialogsManager.InitProcess.WaitByRoutine();

            _manager.TransactionManager.LoadTransaction(_context);
            _manager.AnalyticsManager.SendInitEvents();
            _manager.AnalyticsManager.OnEngineLoad();
            _manager.AnalyticsManager.SendPlayerInventory();
            _manager.Player.RfmCheckCategory(_manager);
            yield return WaitGC();

            _manager.ServerCommandModelController.Init(
                _manager,
                _manager.PlayersManager.Self,
                _manager.RequestManager.BtlConnection);
            _manager.LocalCommandModelController.Activate();
            ClearRawData();
            FreezeSaveIfConfigDataMismatch();

            _manager.Engine.Add((global::Assets.Core.Ecs.System.ISystem)_manager.ModelView.Timers);
            _manager.Engine.Add(_manager.EntityContext.GlobalTimersModelView.System);
            _manager.GpgsAchievementsManager.Init(_manager);
            _manager.GpgsGameStatsManager.Init(_manager);

            CallCompleted();
            _countLoad++;
        }

        private void FreezeSaveIfConfigDataMismatch()
        {
            if (_context.ConnectionInfo.PackageFail || _context.ConnectionInfo.VersionFail)
            {
                global::Extensions.LoadSpecialInfo.LoadInfo();
            }
        }

        private static global::System.Collections.IEnumerator WaitGC()
        {
            yield return global::Assets.Core.Any.GCHelper.CollectGeneration(2, "EngineInitializationStep.WaitGC", true, true);
        }

        private void LogInfo()
        {
        }

        private void ClearRawData()
        {
            _context.PlayerMigratedData = null;
            _context.PlayerLoadedData = null;
        }

        private static void ResetStatics()
        {
            _countLoad = 0;
        }
    }
}
