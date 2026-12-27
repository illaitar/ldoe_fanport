namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class LoadPlayerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private global::Assets.Core.Manager.PlayerLoader _playerLoader;

        public override string StepId => "load_player";
        public override string StepDescription => "Грузим сохранения. Инициализируем GameSceneManager, SoundManager, RequestManager";

        private static string PrintedHybridStoragePath => global::UnityEngine.Application.dataPath + "/printed_hybrid_storage.json";

        public LoadPlayerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            _playerLoader = new global::Assets.Core.Manager.PlayerLoader(_manager);
            // DISABLED_SCOPE: offline mode initializes TsNow directly from local UTC clock
            InitServerTs(global::System.DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            global::Assets.Core.Manager.PlayerLoadResult result = await _playerLoader.Load();
            if (result == null)
            {
                return;
            }

            _context.PlayerMigratedData = result.MigratedSave;
            _context.PlayerLoadedData = result.ServerResponse;
            await TryToResetHybridStorage();
            CallCompleted();
        }

        private void InitServerTs(double serverTs)
        {
            _manager.RequestManager.OnUpdateServerTs -= InitServerTs;
            _context.TsNow.UpdateInitProperties(serverTs, _context.ConnectionInfo.LagTs);
            _manager.GameSceneManager.Init(_manager);
            _manager.SoundManager.Init(_manager);
            _manager.RequestManager.StartUpdateTs(_context.TsNow);
            _playerLoader.TsNowUpdated();
        }

        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> TryToResetHybridStorage()
        {
            return global::Models.Unit.Unit.unit;
        }

        private static string ReadPrintedHybridStorage()
        {
            if (!global::System.IO.File.Exists(PrintedHybridStoragePath))
            {
                return string.Empty;
            }

            return global::System.IO.File.ReadAllText(PrintedHybridStoragePath);
        }
    }
}
