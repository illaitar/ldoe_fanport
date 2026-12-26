// PORTED_CLASS: Assets.Core.Models.Transport.View.TransportView
using System.Collections.Generic;
using Assets.Core.Models.PaintPatterns.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Transport.View
{
    public class TransportView
    {
        // PORTED_RVA: 0x5b921b8
        public string Name { get; }

        // PORTED_RVA: 0x5b921c0
        public string TitleIcon { get; }

        // PORTED_RVA: 0x5b921c8
        public string DriveRequirementId { get; }

        // PORTED_RVA: 0x5b921d0
        public string RequiredPerkId { get; }

        // PORTED_RVA: 0x5b921d8
        public PaintPatternViews PaintPatternViews { get; }

        // PORTED_RVA: 0x5b921e0
        public string UnlockSound { get; }

        // PORTED_RVA: 0x5b921e8
        public string OutOfFuelSound { get; }

        // PORTED_RVA: 0x5b921f0
        public float LootProgressBarScale { get; }

        // PORTED_RVA: 0x5b921f8
        public Vector3 LootProgressBarOffset { get; }

        // PORTED_RVA: 0x5b92204
        public List<string> BreakdownPhrases { get; }

        // PORTED_RVA: 0x5b9220c
        public List<string> OutOfFuelPhrases { get; }

        // PORTED_RVA: 0x5b92214
        public string BigIconId { get; }

        // PORTED_RVA: 0x5b9221c
        public string Description { get; }

        // PORTED_RVA: 0x5b92224
        public string ProgressResourceIcon { get; }

        // PORTED_RVA: 0x5b9222c
        public string GlobalMapIcon { get; }

        // PORTED_RVA: 0x5b92234
        public string GlobalMapPointer { get; }

        // PORTED_RVA: 0x5b9223c
        public string GoToLocationIcon { get; }

        // PORTED_RVA: 0x5b92244
        public TransportView(IDictionary<string, object> node)
        {
            Name = node.GetString("name", string.Empty);
            TitleIcon = node.GetString("title_icon", string.Empty);
            PaintPatternViews = new PaintPatternViews(node.GetNode("paint_patterns"));
            DriveRequirementId = node.GetString("drive_requirement_id", string.Empty);
            RequiredPerkId = node.GetString("required_perk_id", string.Empty);
            UnlockSound = node.GetString("unlock_sound", string.Empty);
            OutOfFuelSound = node.GetString("out_of_fuel_sound", string.Empty);
            LootProgressBarScale = node.GetFloat("loot_progress_bar_scale", 0f);
            LootProgressBarOffset = node.GetFloatList("loot_progress_bar_offset").GetVector3();
            BreakdownPhrases = node.GetStringList("breakdown_phrases");
            OutOfFuelPhrases = node.GetStringList("out_of_fuel_phrases");
            BigIconId = node.GetString("big_icon", string.Empty);
            Description = node.GetString("description", string.Empty);
            ProgressResourceIcon = node.GetString("progress_resource_id", string.Empty);
            GlobalMapIcon = node.GetString("global_map_icon", string.Empty);
            GlobalMapPointer = node.GetString("global_map_pointer", string.Empty);
            GoToLocationIcon = node.GetString("go_to_location_icon", string.Empty);
        }

        // PORTED_RVA: 0x5b92680
        public string GetSoundSet(string paintPatternId)
        {
            return PaintPatternViews[paintPatternId].SoundSet;
        }
    }
}
