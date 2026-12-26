// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class LaboratoryTerminalPerksDescription
    {
        // PORTED_RVA: 0x4fcc854
        public string StorageId { get; }

        // PORTED_RVA: 0x4fcc85c
        public string ReactorEnergyAmount { get; }

        // PORTED_RVA: 0x4fcc864
        public string PerkPayActionId { get; }

        // PORTED_RVA: 0x4fcc86c
        public string RerollActionId { get; }

        // PORTED_RVA: 0x4fcc874
        public int PerksInRow { get; }

        // PORTED_RVA: 0x4fcc87c
        public string PerksListCaption { get; }

        // PORTED_RVA: 0x4fcc884
        public string PerksListInitialDescription { get; }

        // PORTED_RVA: 0x4fcc88c
        public string SelectPerkConfirmationCaption { get; }

        // PORTED_RVA: 0x4fcc894
        public string SelectedPerkPanelCaption { get; }

        // PORTED_RVA: 0x4fcc89c
        public string SelectedPerkPanelDescription { get; }

        // PORTED_RVA: 0x4fcc8a4
        public string SelectedPerkPanelFinalDescription { get; }

        // PORTED_RVA: 0x4fcc8ac
        public string RerollButtonTerm { get; }

        // PORTED_RVA: 0x4fcc8b4
        public string RerollTitleTerm { get; }

        // PORTED_RVA: 0x4fcc8bc
        public string RerollSubtitleTerm { get; }

        // PORTED_RVA: 0x4fcc8c4
        public string RerollDescriptionTerm { get; }

        // PORTED_RVA: 0x4fcc8cc
        public string RerollConfirmButtonTerm { get; }

        // PORTED_RVA: 0x4fcc8d4
        public string RerollDeclineButtonTerm { get; }

        // PORTED_RVA: 0x4fcc8dc
        public float RerollAnimationTime { get; }

        // PORTED_RVA: 0x4fcc8e4
        public string ThreatLockedDescriptionTerm { get; }

        // PORTED_RVA: 0x4fcc8ec
        public string Rarity0Term { get; }

        // PORTED_RVA: 0x4fcc8f4
        public string Rarity1Term { get; }

        // PORTED_RVA: 0x4fcc8fc
        public string Rarity2Term { get; }

        // PORTED_RVA: 0x4fcc904
        public Dictionary<string, PerkDescription> Perks { get; }

        // PORTED_RVA: 0x4fcc90c
        public Dictionary<string, ThreatDescription> Threats { get; }

        // PORTED_RVA: 0x4fcc914
        public Dictionary<string, List<string>> PerksGroups { get; }

        // PORTED_RVA: 0x4fcc91c
        public Dictionary<string, List<string>> ThreatsGroups { get; }

        // PORTED_RVA: 0x4fcc924
        public Dictionary<string, SectorDescription> Sectors { get; }

        // PORTED_RVA: 0x4fcc92c
        public SoundsDescription Sounds { get; }

        // PORTED_RVA: 0x4fcc934
        public LaboratoryTerminalPerksDescription(IDictionary<string, object> descriptionRaw)
        {
            Perks = new Dictionary<string, PerkDescription>();
            Threats = new Dictionary<string, ThreatDescription>();
            PerksGroups = new Dictionary<string, List<string>>();
            ThreatsGroups = new Dictionary<string, List<string>>();
            Sectors = new Dictionary<string, SectorDescription>();

            StorageId = descriptionRaw.GetString("storage_id", string.Empty);
            ReactorEnergyAmount = descriptionRaw.GetString("reactor_energy_amount", string.Empty);
            PerkPayActionId = descriptionRaw.GetString("perk_apply_action_id", string.Empty);
            RerollActionId = descriptionRaw.GetString("perks_reroll_action_id", string.Empty);
            PerksInRow = descriptionRaw.GetInt("perks_in_row_quantity", 0);
            PerksListCaption = descriptionRaw.GetString("perks_list_caption", string.Empty);
            PerksListInitialDescription = descriptionRaw.GetString("perks_list_initial_description", string.Empty);
            SelectPerkConfirmationCaption = descriptionRaw.GetString("select_perk_confirmation_caption", string.Empty);
            SelectedPerkPanelCaption = descriptionRaw.GetString("selected_perk_panel_caption", string.Empty);
            SelectedPerkPanelDescription = descriptionRaw.GetString("selected_perk_panel_description", string.Empty);
            SelectedPerkPanelFinalDescription = descriptionRaw.GetString("selected_perk_panel_final_description", string.Empty);
            RerollButtonTerm = descriptionRaw.GetString("reroll_button_term", string.Empty);
            RerollTitleTerm = descriptionRaw.GetString("reroll_title_term", string.Empty);
            RerollSubtitleTerm = descriptionRaw.GetString("reroll_subtitle_term", string.Empty);
            RerollDescriptionTerm = descriptionRaw.GetString("reroll_description_term", string.Empty);
            RerollConfirmButtonTerm = descriptionRaw.GetString("reroll_confirm_button_term", string.Empty);
            RerollDeclineButtonTerm = descriptionRaw.GetString("reroll_decline_button_term", string.Empty);
            RerollAnimationTime = descriptionRaw.GetFloat("reroll_animation_time", 0f);
            ThreatLockedDescriptionTerm = descriptionRaw.GetString("threat_locked_description", string.Empty);
            Rarity0Term = descriptionRaw.GetString("rarity_0_term", string.Empty);
            Rarity1Term = descriptionRaw.GetString("rarity_1_term", string.Empty);
            Rarity2Term = descriptionRaw.GetString("rarity_2_term", string.Empty);

            IDictionary<string, object> perksNode = descriptionRaw.TryGetNode("perks");
            foreach (string key in perksNode.Keys)
            {
                Perks.Add(key, new PerkDescription(perksNode.TryGetNode(key)));
            }

            IDictionary<string, object> threatsNode = descriptionRaw.TryGetNode("threats");
            foreach (string key in threatsNode.Keys)
            {
                Threats.Add(key, new ThreatDescription(threatsNode.TryGetNode(key)));
            }

            IDictionary<string, object> perksGroupsNode = descriptionRaw.TryGetNode("perks_groups");
            foreach (string key in perksGroupsNode.Keys)
            {
                PerksGroups.Add(key, perksGroupsNode.GetStringList(key));
            }

            IDictionary<string, object> threatsGroupsNode = descriptionRaw.TryGetNode("threats_groups");
            foreach (string key in threatsGroupsNode.Keys)
            {
                ThreatsGroups.Add(key, threatsGroupsNode.GetStringList(key));
            }

            IDictionary<string, object> sectorsNode = descriptionRaw.TryGetNode("sectors");
            foreach (string key in sectorsNode.Keys)
            {
                Sectors.Add(key, new SectorDescription(sectorsNode.TryGetNode(key)));
            }

            Sounds = new SoundsDescription(descriptionRaw.TryGetNode("sounds"));
        }

        // PORTED_RVA: 0x4fced04
        public bool TryGetPerkDescription(string perkId, out PerkDescription perkDescription)
        {
            return Perks.TryGetValue(perkId, out perkDescription);
        }

        // PORTED_RVA: 0x4fced6c
        public bool TryGetThreatDescription(string threatId, out ThreatDescription threatDescription)
        {
            return Threats.TryGetValue(threatId, out threatDescription);
        }
    }
}
