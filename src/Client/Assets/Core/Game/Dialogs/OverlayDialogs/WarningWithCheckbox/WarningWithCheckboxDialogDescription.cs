// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox.WarningWithCheckboxDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox
{
    public sealed class WarningWithCheckboxDialogDescription
    {
        // PORTED_RVA: 0x4f27bb4
        public string TitleTerm { get; }

        // PORTED_RVA: 0x4f27bbc
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f27bc4
        public string DontNotifyLabelTerm { get; }

        // PORTED_RVA: 0x4f27bcc
        public string OkButtonLabelTerm { get; }

        // PORTED_RVA: 0x4f27428
        public WarningWithCheckboxDialogDescription(IDictionary<string, object> descrNode)
        {
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            DescriptionTerm = descrNode.GetString("description_term", string.Empty);
            DontNotifyLabelTerm = descrNode.GetString("dont_notify_label_term", string.Empty);
            OkButtonLabelTerm = descrNode.GetString("ok_button_label_term", "ui_battler_win_dialog_button_continue");
        }
    }
}
