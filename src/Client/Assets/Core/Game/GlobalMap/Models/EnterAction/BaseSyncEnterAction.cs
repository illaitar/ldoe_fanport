// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.BaseSyncEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public abstract class BaseSyncEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.AbstractSyncEnterAction
    {
        private readonly global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog _notifyDialog;

        // PORTED_RVA: 0x485060c
        protected BaseSyncEnterAction(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Sync.Utils.IBattleConnection battleConnection)
            : base(manager, battleConnection)
        {
            _notifyDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog>("show_message_notify");
        }

        // PORTED_RVA: 0x48506bc
        protected void ShowSyncAllowDialog()
        {
            if (_notifyDialog.IsShow)
            {
                return;
            }
            string caption = global::I2.Loc.LocalizationManager.GetTermTranslation("ui_update_game_dialog_caption", true, 0, true, false, null, null, true);
            string message = global::I2.Loc.LocalizationManager.GetTermTranslation("ui_sync_update_game_dialog_message", true, 0, true, false, null, null, true);
            _notifyDialog.SetText(caption, message);
            _notifyDialog.Show();
        }

        // PORTED_RVA: 0x48507e0
        public override void Dispose()
        {
            if (_notifyDialog != null && _notifyDialog.IsShow)
            {
                _notifyDialog.Hide();
            }
        }
    }
}
