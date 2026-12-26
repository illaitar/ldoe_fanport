// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.GraphicsQualityView
using Assets.Core.Game.Battle.Location.SunLight;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public readonly struct GraphicsQualityView
    {
        public string QualityDescription { get; }
        public GraphicsQuality Quality { get; }

        // PORTED_RVA: 0x4f03f4c
        public GraphicsQualityView(string qualityDescription, GraphicsQuality quality)
        {
            QualityDescription = qualityDescription;
            Quality = quality;
        }
    }
}
