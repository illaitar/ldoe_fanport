// PORTED_CLASS: Assets.Core.Models.PcSettings.PcGraphicsSettingsSaveHandler
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PcSettings
{
    public class PcGraphicsSettingsSaveHandler : ISaveableSettings
    {
        private readonly PcGraphicsSettings _graphicsSettings;
        private const string _resolutionKey = "resolution";
        private const string _fullScreenModeKey = "fullscreen_mode";

        // PORTED_RVA: 0x5cbc4e4
        public string SaveNodeName => "video";

        // PORTED_RVA: 0x5cbc524
        public PcGraphicsSettingsSaveHandler(PcGraphicsSettings graphicsSettings)
        {
            _graphicsSettings = graphicsSettings;
        }

        // PORTED_RVA: 0x5cbc554
        public void Save(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey(_resolutionKey);
            writer.WriteArrayStart();
            writer.WriteValue(_graphicsSettings.CurrentResolution.x);
            writer.NextValue();
            writer.WriteValue(_graphicsSettings.CurrentResolution.y);
            writer.WriteArrayEnd();
            writer.NextValue();
            writer.WriteKeyValue(_fullScreenModeKey, (int)_graphicsSettings.CurrentFullScreenMode);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5cbc9a0
        public void Load(IDictionary<string, object> saveDictionary)
        {
            IDictionary<string, object> node = saveDictionary.GetNode(SaveNodeName);
            int fullScreenMode = node.GetInt(_fullScreenModeKey, -1);
            if (fullScreenMode != -1)
            {
                _graphicsSettings.SetFullScreenMode((FullScreenMode)fullScreenMode);
            }
            Vector2Int resolution = node.GetVector2Int(_resolutionKey, default);
            if (resolution != Vector2Int.zero)
            {
                _graphicsSettings.SetResolution(resolution.x, resolution.y);
            }
        }
    }
}
