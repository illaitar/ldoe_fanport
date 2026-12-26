using Assets.Core.Manager.Requests.Socket;
using Assets.Core.Models.Save;
using Client.Auth.Session;
using Extensions;
using Models.Model.Long;

namespace Assets.Core.Manager
{
    public sealed class SaveValidateController
    {
        private readonly GameManager _manager;
        private readonly CheckSaveRewritingModel _checkSaveRewriting;
        private bool _inited;
        private ILong _syncBlobVersion;

        public SaveValidateController(GameManager manager)
        {
            _manager = manager;
            _checkSaveRewriting = new CheckSaveRewritingModel(_manager.CryptoManager);
        }

        public void Init()
        {
            if (_inited)
            {
                return;
            }
            _inited = true;
            _syncBlobVersion = _manager.Player.Context.SyncModels.UserTempUpdater.Entity.Get<ILong>("blob_version");
            _manager.CryptoManager.SetLastBlobSaveVersion(_syncBlobVersion.Value);
            _syncBlobVersion.ValueChanged += OnBlobVersionAmountChanged;
            _manager.GameSessionManager.SessionClosed += OnClosed;
        }

        private void OnClosed(IGameSession session)
        {
            GamePaused(_manager.SyncGameManager.UserNow.Get);
        }

        public void GamePaused(double nowTs)
        {
            if (!_inited)
            {
                return;
            }
            _checkSaveRewriting.GamePaused(nowTs);
            SocketRequest.Freeze();
        }

        private void OnBlobVersionAmountChanged(ILong _, long __, long newAmount)
        {
            if (!_checkSaveRewriting.Paused)
            {
                return;
            }
            _checkSaveRewriting.GameResume();
            if (OutdatedClientChecker.IsOutdated(_manager))
            {
                _manager.WaitRestartScene();
                _manager.ModalDialogsManager.UpdateGameDialogController.Show();
                return;
            }
            if (_checkSaveRewriting.CheckToRestartApplication(newAmount))
            {
                _manager.WaitRestartScene();
                LoadSpecialInfo.LoadMemoryComplete();
                _manager.ModalDialogsManager.SaveOutdatedDialog.Show();
                return;
            }
            SocketRequest.Unfreeze();
            RestartGameIfNeeded();
        }

        private void RestartGameIfNeeded()
        {
            double now = _manager.Player.Context.SyncUserNow.Get;
            bool needReload = _checkSaveRewriting.CheckNeedReloadSingleScene(now);
            bool isSync = _manager.Player.Character.States["is_sync"].Activated;
            if ((needReload || isSync) && !_manager.LoadCompleted && !_manager.GameSceneManager.IsLoading)
            {
                _manager.RestartScene();
            }
        }

        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            _syncBlobVersion.ValueChanged -= OnBlobVersionAmountChanged;
            _manager.GameSessionManager.SessionClosed -= OnClosed;
        }
    }
}
