// PORTED_CLASS: Assets.Core.Models.PcSettings.Descriptions.PcSettingsConfigDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PcSettings.Descriptions
{
    public class PcSettingsConfigDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cbf340
        public DefaultGraphicsQualitySettings DefaultGraphicsQuality { get; }

        // PORTED_RVA: 0x5cbf348
        public PcGraphicsSettingsDescription GraphicsSettingsDescription { get; }

        // PORTED_RVA: 0x5cbf350
        public PcAudioSettingsDescription AudioSettingsDescription { get; }

        // PORTED_RVA: 0x5cbf358
        public PcControlsSettingsDescription ControlsSettingsDescription { get; }

        // PORTED_RVA: 0x5cbf360
        public PcSettingsConfigDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DefaultGraphicsQuality = new DefaultGraphicsQualitySettings(descrNode.TryGetNode("default_graphics_quality"));
            GraphicsSettingsDescription = new PcGraphicsSettingsDescription("graphics", descrNode.GetNode("graphics"));
            AudioSettingsDescription = new PcAudioSettingsDescription("audio", descrNode.GetNode("audio"));
            ControlsSettingsDescription = new PcControlsSettingsDescription("controls", descrNode.GetNode("controls"));
        }
    }
}
