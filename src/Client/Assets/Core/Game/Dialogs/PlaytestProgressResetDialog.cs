// PORTED_CLASS: Assets.Core.Game.Dialogs.PlaytestProgressResetDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public sealed class PlaytestProgressResetDialog : YesNowNotifyDialog
    {
        [Space]
        [SerializeField]
        private CustomText _caption;
        [SerializeField]
        private CustomText _question;
        [SerializeField]
        private CustomText _confirmLabel;
        [SerializeField]
        private CustomText _cancelLabel;

        // PORTED_RVA: 0x4d2ed1c
        protected override void Localize()
        {
            bool flag = LocalizationManager.CurrentLanguageCode?.StartsWith("ru", System.StringComparison.OrdinalIgnoreCase) ?? false;
            _caption.text = flag ? "Прогресс прошлого плейтеста" : "Previous playtest progress";
            _question.text = flag
                ? "С сервера загружен прогресс прошлого плейтеста. Он может помешать нормальному плейтесту.\n\nСтереть старые данные? Игра загрузится заново с новым аккаунтом."
                : "Progress from a previous playtest was loaded from the server. It may get in the way of this playtest.\n\nErase the old data? The game will load again with a new account.";
            _confirmLabel.text = flag ? "Да" : "Yes";
            _cancelLabel.text = flag ? "Нет" : "No";
        }

        // PORTED_RVA: 0x4d2eec0
        public PlaytestProgressResetDialog()
        {
        }
    }
}
