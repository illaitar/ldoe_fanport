// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.AbstractSyncEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public abstract class AbstractSyncEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.AbstractEnterAction
    {
        private readonly global::Assets.Core.Sync.Utils.IBattleConnection _battleConnection;
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.OverlayDialogsController _globalMapDialogs;
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog _notifyDialog;

        protected abstract string GetHeaderTerm { get; }
        protected abstract string GetTextTerm { get; }
        protected abstract string GetFailTextTerm { get; }

        // PORTED_RVA: 0x484fba4
        protected AbstractSyncEnterAction(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Sync.Utils.IBattleConnection battleConnection)
            : base(manager)
        {
            _battleConnection = battleConnection;
            _globalMapDialogs = _manager.ModelView.DialogsModel.OverlayDialogs;
            _notifyDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog>("show_message_notify");
        }

        // PORTED_RVA: 0x484fca0
        protected void StartBattle()
        {
            if (_battleConnection.IsConnecting)
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog dialog = _globalMapDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog>("sync_start_battle");
            string header = global::I2.Loc.LocalizationManager.GetTermTranslation(GetHeaderTerm, true, 0, true, false, null, null, true);
            string text = global::I2.Loc.LocalizationManager.GetTermTranslation(GetTextTerm, true, 0, true, false, null, null, true);
            dialog.SetText(header, text);
            dialog.Show();
            _battleConnection.Connected += OnBattleConnected;
            _battleConnection.Failed += OnBattleConnectFailed;
        }

        // PORTED_RVA: 0x484ff9c
        protected virtual void OnBattleConnected()
        {
            RemoveListeners();
            _globalMapDialogs.Hide("sync_start_battle");
        }

        // PORTED_RVA: 0x485017c
        private void OnBattleConnectFailed()
        {
            RemoveListeners();
            _globalMapDialogs.Hide("sync_start_battle");
            string title = global::I2.Loc.LocalizationManager.GetTermTranslation("sync_dialog_error_title", true, 0, true, false, null, null, true);
            string text = global::I2.Loc.LocalizationManager.GetTermTranslation(GetFailTextTerm, true, 0, true, false, null, null, true);
            _notifyDialog.SetText(title, text);
            _notifyDialog.Show();
        }

        // PORTED_RVA: 0x484fff8
        private void RemoveListeners()
        {
            _battleConnection.Connected -= OnBattleConnected;
            _battleConnection.Failed -= OnBattleConnectFailed;
        }

        // PORTED_RVA: 0x48502a4
        public override void Dispose()
        {
            RemoveListeners();
            _manager.ModelView.DialogsModel.OverlayDialogs.Hide("show_message_notify");
        }
    }
}
