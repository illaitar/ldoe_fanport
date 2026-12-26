// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog.ServerErrorNotifier
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog
{
    public static class ServerErrorNotifier
    {
        // PORTED_RVA: 0x684c470
        public static void NotifyIfServerError<T>(this IEither<IValue, T> success, GameManager manager)
        {
            if (success.IsRight)
            {
                return;
            }

            if (success.AsLeft.AsString(string.Empty) == "network")
            {
                manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("network_error_warning_message"));
            }
        }
    }
}
