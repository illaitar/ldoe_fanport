// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcPauseMenuSettingsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Core.Game.Input.View;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PcPauseMenuSettingsDescription : Description
    {
        public PcViewControlsSettingsDescription ControlsSettingsDescription { get; }
        public PcViewMainSettingsDescription MainSettingsDescription { get; }
        public PauseMenuConfirmModalDialogDescription ResetToDefaultsDialogDescription { get; }

        // PORTED_RVA: 0x4f02d04
        public PcPauseMenuSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ControlsSettingsDescription = new PcViewControlsSettingsDescription("controls_settings_view", descrNode.GetNode("controls_settings_view"));
            MainSettingsDescription = new PcViewMainSettingsDescription("main_settings_view", descrNode.GetNode("main_settings_view"));
            ResetToDefaultsDialogDescription = new PauseMenuConfirmModalDialogDescription(descrNode.GetNode("reset_to_defaults_dialog_view"));
        }
    }
}
