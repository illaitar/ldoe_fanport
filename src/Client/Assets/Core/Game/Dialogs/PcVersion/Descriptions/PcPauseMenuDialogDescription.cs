// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcPauseMenuDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PcPauseMenuDialogDescription : Description
    {
        public PcPauseMenuSettingsDescription SettingsDescription { get; }
        public PauseMenuConfirmModalDialogDescription ConfirmExitDialog { get; }

        // PORTED_RVA: 0x4f02bdc
        public PcPauseMenuDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SettingsDescription = new PcPauseMenuSettingsDescription("settings_view", descrNode.GetNode("settings_view"));
            ConfirmExitDialog = new PauseMenuConfirmModalDialogDescription(descrNode.GetNode("exit_game_dialog_view"));
        }
    }
}
