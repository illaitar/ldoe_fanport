// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeDialogHelper
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public static class BehaviourNodeDialogHelper
    {
        // PORTED_RVA: 0x4a45d6c
        public static bool TryGetCurrentDialog(Player player, string dialogId, out DialogController dialog)
        {
            dialog = null;
            DialogsController dialogs = player.Context.ModelView.DialogsModel.Dialogs;
            if (dialogs == null || dialogs.CurrentDialog == null)
            {
                return false;
            }

            dialog = dialogs.CurrentDialog;
            if (!dialog.IsShow)
            {
                return false;
            }

            if (string.IsNullOrEmpty(dialogId))
            {
                return true;
            }

            return dialog.DialogId == dialogId;
        }

        // PORTED_RVA: 0x4a45ea8
        public static bool TryGetCurrentWorkbench(Player player, out IWorkbench workbench)
        {
            workbench = null;
            return TryGetCurrentDialog(player, string.Empty, out DialogController dialog) && TryGetWorkbench(dialog, out workbench);
        }

        // PORTED_RVA: 0x4a45f14
        private static bool TryGetWorkbench(DialogController dialog, out IWorkbench workbench)
        {
            if (dialog is IWorkbenchDialog workbenchDialog)
            {
                workbench = workbenchDialog.Workbench;
            }
            else
            {
                workbench = dialog.GetParam<IWorkbench>("workbench");
            }

            return workbench != null;
        }
    }
}
