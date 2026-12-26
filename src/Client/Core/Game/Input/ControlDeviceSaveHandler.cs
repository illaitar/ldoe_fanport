using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.PcSettings;
using Extensions;

namespace Core.Game.Input
{
    public class ControlDeviceSaveHandler : ISaveableSettings
    {
        private const string _deviceTerm = "device";
        private readonly InputControlDeviceSettings _controlDeviceSettings;

        public string SaveNodeName => "control_device";

        public ControlDeviceSaveHandler(InputControlDeviceSettings controlDeviceSettings)
        {
            _controlDeviceSettings = controlDeviceSettings;
        }

        public void Save(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("device", _controlDeviceSettings.ActiveDevice);
            writer.WriteDictionaryEnd();
        }

        public void Load(IDictionary<string, object> saveDictionary)
        {
            string device = saveDictionary.GetNode("control_device").GetString("device", "");
            if (!string.IsNullOrEmpty(device) && !(device == "keyboard/mouse"))
            {
                _controlDeviceSettings.SwitchCurrentDevice(device);
            }
        }
    }
}
