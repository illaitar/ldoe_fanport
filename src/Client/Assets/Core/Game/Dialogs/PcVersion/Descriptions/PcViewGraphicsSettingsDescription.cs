// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcViewGraphicsSettingsDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public class PcViewGraphicsSettingsDescription : Description
    {
        public char ResolutionsWidthAndHeightSeparator { get; }
        public FullScreenModeView[] FullScreenModes { get; }
        public GraphicsQualityView[] QualityPresets { get; }
        public ShortcutsDescriptionView[] ShortcutsDescriptions { get; }

        // PORTED_RVA: 0x4f030c4
        public PcViewGraphicsSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResolutionsWidthAndHeightSeparator = descrNode.GetString("resolutions_width_and_height_separator", "").ToCharArray(0, 1)[0];

            IDictionary<string, object> qualityPresetsNode = descrNode.GetNode("quality_presets_descriptions");
            QualityPresets = new GraphicsQualityView[qualityPresetsNode.Count];
            CollectQualityPresets(qualityPresetsNode, QualityPresets);

            IDictionary<string, object> fullScreenModesNode = descrNode.GetNode("fullscreen_modes_descriptions");
            FullScreenModes = new FullScreenModeView[fullScreenModesNode.Count];
            CollectFullScreenModes(fullScreenModesNode, FullScreenModes);

            IDictionary<string, object> shortcutsNode = descrNode.GetNode("shortcuts_descriptions");
            ShortcutsDescriptions = new ShortcutsDescriptionView[shortcutsNode.Count];
            CollectShortcutsDescriptions(shortcutsNode, ShortcutsDescriptions);
        }

        // PORTED_RVA: 0x4f033f8
        private void CollectQualityPresets(IDictionary<string, object> descrNode, GraphicsQualityView[] presetsArray)
        {
            int index = 0;
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                presetsArray[index] = new GraphicsQualityView(pair.Value.ToString(), ToGraphicsQuality(pair.Key));
                index++;
            }
        }

        // PORTED_RVA: 0x4f03758
        private void CollectFullScreenModes(IDictionary<string, object> descrNode, FullScreenModeView[] modesArray)
        {
            int index = 0;
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                modesArray[index] = new FullScreenModeView(pair.Value.ToString(), FullScreenModeExtensions.StringToFullScreenMode(pair.Key));
                index++;
            }
        }

        // PORTED_RVA: 0x4f03aa4
        private void CollectShortcutsDescriptions(IDictionary<string, object> descrNode, ShortcutsDescriptionView[] descriptionsViews)
        {
            int index = 0;
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                bool isEnabled = ToShortcutsIsEnabled(pair.Key);
                descriptionsViews[index] = new ShortcutsDescriptionView(pair.Value.ToString(), isEnabled);
                index++;
            }
        }

        // PORTED_RVA: 0x4f03de8
        private GraphicsQuality ToGraphicsQuality(string str)
        {
            if (str == "ultra_low")
            {
                return GraphicsQuality.UltraLow;
            }
            if (str == "low")
            {
                return GraphicsQuality.Low;
            }
            if (str == "high")
            {
                return GraphicsQuality.High;
            }
            if (str == "ultra")
            {
                return GraphicsQuality.Ultra;
            }
            return null;
        }

        // PORTED_RVA: 0x4f03fa4
        private bool ToShortcutsIsEnabled(string key)
        {
            if (key == "enabled")
            {
                return true;
            }
            if (key == "disabled")
            {
                return false;
            }
            return false;
        }
    }
}
