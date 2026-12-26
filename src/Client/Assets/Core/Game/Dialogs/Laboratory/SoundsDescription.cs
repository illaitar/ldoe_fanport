// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.SoundsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class SoundsDescription
    {
        // PORTED_RVA: 0x4fcef38
        public string DialogOpen { get; }

        // PORTED_RVA: 0x4fcef40
        public string DialogClose { get; }

        // PORTED_RVA: 0x4fcef48
        public string PerkClicked { get; }

        // PORTED_RVA: 0x4fcef50
        public string PerkConfirmationButton { get; }

        // PORTED_RVA: 0x4fcef58
        public string PerkConfirmationPanelAppearance { get; }

        // PORTED_RVA: 0x4fcef60
        public string PerkConfirmationPanelButtonApply { get; }

        // PORTED_RVA: 0x4fcef68
        public string PerkConfirmationPanelButtonDecline { get; }

        // PORTED_RVA: 0x4fcef70
        public string PerkConfirmedPanelAppearance { get; }

        // PORTED_RVA: 0x4fcef78
        public string RerollButton { get; }

        // PORTED_RVA: 0x4fcef80
        public string RerollPanelAppearance { get; }

        // PORTED_RVA: 0x4fcef88
        public string RerollDecline { get; }

        // PORTED_RVA: 0x4fcef90
        public string RerollConfirm { get; }

        // PORTED_RVA: 0x4fcef98
        public string RerollAnimation { get; }

        // PORTED_RVA: 0x4fcefa0
        public string ThreatsDescriptionButton { get; }

        // PORTED_RVA: 0x4fcefa8
        public string ThreatsDescriptionPanelAppearance { get; }

        // PORTED_RVA: 0x4fcefb0
        public string ThreatsDescriptioPanelCloseButton { get; }

        // PORTED_RVA: 0x4fce918
        public SoundsDescription(IDictionary<string, object> node)
        {
            DialogOpen = node.GetString("dialog_open", string.Empty);
            DialogClose = node.GetString("dialog_close", string.Empty);
            PerkClicked = node.GetString("perk_clicked", string.Empty);
            PerkConfirmationButton = node.GetString("perk_confirmation_button", string.Empty);
            PerkConfirmationPanelAppearance = node.GetString("perk_confirmation_panel_appearance", string.Empty);
            PerkConfirmationPanelButtonApply = node.GetString("perk_confirmation_panel_button_apply", string.Empty);
            PerkConfirmationPanelButtonDecline = node.GetString("perk_confirmation_panel_button_decline", string.Empty);
            PerkConfirmedPanelAppearance = node.GetString("perk_confirmed_panel_appearance", string.Empty);
            RerollButton = node.GetString("reroll_button", string.Empty);
            RerollPanelAppearance = node.GetString("reroll_panel_appearance", string.Empty);
            RerollDecline = node.GetString("reroll_decline", string.Empty);
            RerollConfirm = node.GetString("reroll_confirm", string.Empty);
            RerollAnimation = node.GetString("reroll_animation", string.Empty);
            ThreatsDescriptionButton = node.GetString("threats_description_button", string.Empty);
            ThreatsDescriptionPanelAppearance = node.GetString("threats_description_panel_appearance", string.Empty);
            ThreatsDescriptioPanelCloseButton = node.GetString("threats_description_panel_close_button", string.Empty);
        }
    }
}
