// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality
namespace Assets.Core.Game.Battle.Location.SunLight
{
    [global::System.Serializable]
    public class GraphicsQuality
    {
        // PORTED_RVA: 0x4b8cf7c
        public static global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality UltraLow = new global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality(-1);
        public static global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality Low = new global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality(0);
        public static global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality High = new global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality(1);
        public static global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality Ultra = new global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality(2);
        public readonly int Level;

        // PORTED_RVA: 0x4b8cf54
        private GraphicsQuality(int level)
        {
            Level = level;
        }
    }
}
