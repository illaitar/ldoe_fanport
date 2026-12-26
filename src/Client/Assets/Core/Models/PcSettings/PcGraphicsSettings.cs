// PORTED_CLASS: Assets.Core.Models.PcSettings.PcGraphicsSettings
using System.Linq;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings.Descriptions;
using UnityEngine;

namespace Assets.Core.Models.PcSettings
{
    public class PcGraphicsSettings
    {
        private readonly GameManager _manager;
        private readonly PcSettingsConfigDescription _description;

        // PORTED_RVA: 0x5cbc090
        // PORTED_RVA: 0x5cbc098
        public Vector2Int CurrentResolution { get; private set; }

        // PORTED_RVA: 0x5cbc0a0
        // PORTED_RVA: 0x5cbc0a8
        public FullScreenMode CurrentFullScreenMode { get; private set; }

        // PORTED_RVA: 0x5cbc0b0
        private GraphicsQuality DefaultQuality => ToGraphicsQuality(SystemRequirementHelper.GetAutoQualityLevel());

        // PORTED_RVA: 0x5cbc180
        private FullScreenMode DefaultFullScreenMode => _description.GraphicsSettingsDescription.DefaultFullScreenMode;

        // PORTED_RVA: 0x5cbc1a4
        private Vector2Int DefaultResolution => _description.GraphicsSettingsDescription.UseCustomResolutions
            ? _description.GraphicsSettingsDescription.SupportedResolutions.Last()
            : new Vector2Int(ScreenResolutionHelper.SystemWidth, ScreenResolutionHelper.SystemHeight);

        // PORTED_RVA: 0x5cbc274
        public PcGraphicsSettings(GameManager manager)
        {
            _manager = manager;
            _description = manager.References.PcSettingsConfigDescription;
            CurrentResolution = new Vector2Int(Screen.width, Screen.height);
            CurrentFullScreenMode = Screen.fullScreenMode;
        }

        // PORTED_RVA: 0x5cbc2fc
        public void SetResolution(int width, int height)
        {
            SetResolutionInternal(new Vector2Int(width, height));
        }

        // PORTED_RVA: 0x5cbc398
        public void SetFullScreenMode(FullScreenMode mode)
        {
            CurrentFullScreenMode = mode;
            Screen.fullScreenMode = mode;
        }

        // PORTED_RVA: 0x5cbc3b0
        public void SetQuality(GraphicsQuality quality)
        {
            _manager.GraphicsQualityController.SetQuality(quality);
        }

        // PORTED_RVA: 0x5cbc3d4
        public void ResetToDefaults()
        {
            SetResolutionInternal(DefaultResolution);
            SetFullScreenMode(DefaultFullScreenMode);
            SetQuality(DefaultQuality);
        }

        // PORTED_RVA: 0x5cbc448
        public bool IsDefaultSettings()
        {
            return CurrentResolution == DefaultResolution
                && _manager.QualityChanged.Item == DefaultQuality
                && CurrentFullScreenMode == DefaultFullScreenMode;
        }

        // PORTED_RVA: 0x5cbc308
        private void SetResolutionInternal(Vector2Int resolution)
        {
            if (_description.GraphicsSettingsDescription.SupportedResolutions.Contains(resolution))
            {
                Screen.SetResolution(resolution.x, resolution.y, Screen.fullScreen);
                CurrentResolution = resolution;
            }
        }

        // PORTED_RVA: 0x5cbc0c8
        private GraphicsQuality ToGraphicsQuality(int level)
        {
            switch (level)
            {
                case -1:
                    return GraphicsQuality.UltraLow;
                case 0:
                    return GraphicsQuality.Low;
                case 1:
                    return GraphicsQuality.High;
                default:
                    return GraphicsQuality.Ultra;
            }
        }
    }
}
