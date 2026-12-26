namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors
{
    public class SyncSceneSelector
    {
        private readonly global::LdoeClient.Models.Battle.IFindBattleModel _findBattleModel;
        private readonly global::LdoeClient.Models.Battle.IBattleSessionModel _battleSessionModel;
        private readonly global::LdoeClient.Models.Battle.IBattleModel _battleModel;
        private readonly global::LdoeClient.Models.IUserModel _userModel;
        private readonly global::LdoeClient.Models.ISyncCheckerModel _syncCheckerModel;
        private readonly global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private readonly global::Assets.Core.Sync.Controllers.Battle.SyncFindBattleController _syncFindBattleController;
        private readonly global::Client.Models.References.References _references;

        public event global::System.Action<string> Selected;
        public event global::System.Action Failed;

        private bool IsPlayerInSync => _characterModel.States["is_sync"].Activated;

        public SyncSceneSelector(global::Assets.Core.Manager.GameManager gameManager)
        {
            global::Assets.Core.Sync.Controllers.SyncGameManager syncGameManager = gameManager.SyncGameManager;
            global::LdoeClient.Controllers.ISyncModels models = syncGameManager.Models;
            _findBattleModel = models.FindBattleModel;
            _battleSessionModel = models.BattleSessionModel;
            _battleModel = models.BattleModel;
            _userModel = models.UserModel;
            _syncCheckerModel = gameManager.SyncChecker;
            _characterModel = gameManager.Player.Character;
            _references = gameManager.References;
            global::Assets.Core.Sync.Controllers.SyncSenders senders = syncGameManager.Senders;
            _syncFindBattleController = new global::Assets.Core.Sync.Controllers.Battle.SyncFindBattleController(
                _findBattleModel,
                senders.FindBattleSender,
                senders.FindMetroBattleSender,
                senders.FindApartmentBattleSender,
                senders.FindBuilderShopBattleSender,
                senders.PvpBattleSender);
        }

        public void Start()
        {
            if (!IsPlayerInSync)
            {
                EndWithFail();
                return;
            }

            _battleSessionModel.NewBattleSessionStarted += TrySelectSyncBattleOrMap;
            _battleSessionModel.CurrentBattleSessionClosed += TrySelectSyncBattleOrMap;
            _battleSessionModel.ChangingCanceled += TrySelectSyncBattleOrMap;
            _findBattleModel.FindFailed += OnFindBattleFail;
            _syncFindBattleController.Activate();
            WaitForBattleSessionModelReady();
        }

        private void WaitForBattleSessionModelReady()
        {
            if (_battleSessionModel.State == global::LdoeClient.Models.Battle.BattleSessionState.Changing)
            {
                return;
            }

            TrySelectSyncBattleOrMap();
        }

        private void TrySelectSyncBattleOrMap()
        {
            if (_battleSessionModel.State == global::LdoeClient.Models.Battle.BattleSessionState.Running)
            {
                global::Assets.Core.Models.Sync.SyncBattleViewDescription battleView =
                    _references.SyncBattleViewDescriptions[_battleModel.FieldCurrentBattle.Id];
                global::Assets.Core.Models.Sync.SyncLocationViewDescription locationView =
                    _references.SyncLocationViewDescriptions[battleView.Location];
                EndWithSelect(locationView.Scene);
                return;
            }

            if (!_syncCheckerModel.IsSyncVersionAllow)
            {
                _characterModel.States["is_sync"].Deactivate(_characterModel);
                EndWithFail();
                return;
            }

            if (_userModel.PlayerDiedInSyncLocation)
            {
                _findBattleModel.FindStart(global::LdoeClient.Models.Battle.FindBattleType.Default);
                return;
            }

            EndWithSelect("sync_global_map");
        }

        private void OnFindBattleFail(global::Framework.Legacy.Core.Value.IValue value)
        {
            WaitForBattleSessionModelReady();
        }

        private void EndWithSelect(string sceneName)
        {
            RemoveListeners();
            Selected?.Invoke(sceneName);
        }

        private void EndWithFail()
        {
            RemoveListeners();
            Failed?.Invoke();
        }

        private void RemoveListeners()
        {
            _battleSessionModel.NewBattleSessionStarted -= TrySelectSyncBattleOrMap;
            _battleSessionModel.CurrentBattleSessionClosed -= TrySelectSyncBattleOrMap;
            _battleSessionModel.ChangingCanceled -= TrySelectSyncBattleOrMap;
            _findBattleModel.FindFailed -= OnFindBattleFail;
            _syncFindBattleController.Deactivate();
        }
    }
}
