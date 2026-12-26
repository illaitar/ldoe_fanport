// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PauseMenuConfirmModalDialogDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PauseMenuConfirmModalDialogDescription
    {
        public string TitleDescription { get; }
        public string MainDescription { get; }
        public string CancelButtonDescription { get; }
        public string ConfirmButtonDescription { get; }

        // PORTED_RVA: 0x4f02a88
        public PauseMenuConfirmModalDialogDescription(IDictionary<string, object> descrNode)
        {
            TitleDescription = descrNode.GetString("title_description", "");
            MainDescription = descrNode.GetString("main_description", "");
            CancelButtonDescription = descrNode.GetString("button_cancel_description", "");
            ConfirmButtonDescription = descrNode.GetString("button_confirm_description", "");
        }
    }
}
