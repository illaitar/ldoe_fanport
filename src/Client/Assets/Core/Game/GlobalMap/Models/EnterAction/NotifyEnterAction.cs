// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.NotifyEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public class NotifyEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.DefaultEnterAction
    {
        // PORTED_RVA: 0x4850a9c
        public NotifyEnterAction(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x4850acc
        public override void Do()
        {
            global::Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyWarningDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyWarningDialog>("custom_notify_warning");
            if (dialog.IsShow)
            {
                return;
            }
            dialog.Setup(_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.NotifyContentId);
            dialog.AddOnConfirm(OnConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x4850c04
        private void OnConfirm(bool result)
        {
            base.Do();
        }

        // PORTED_RVA: 0x4850c1c
        public override void Dispose()
        {
        }
    }
}
