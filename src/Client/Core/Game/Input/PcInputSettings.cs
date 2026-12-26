using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;

namespace Core.Game.Input
{
    public class PcInputSettings
    {
        private readonly List<ISaveableSettings> _saveables;

        public InputRebinder InputRebinder { get; }
        public InputControlDeviceSettings ControlDeviceSettings { get; }

        public PcInputSettings(InputController input, GameManager manager)
        {
            InputRebinder = new InputRebinder(input, manager);
            ControlDeviceSettings = new InputControlDeviceSettings();
            InputBindingsSaveHandler bindingsSaveHandler = new InputBindingsSaveHandler(InputRebinder, input.Controls.asset);
            ControlDeviceSaveHandler controlDeviceSaveHandler = new ControlDeviceSaveHandler(ControlDeviceSettings);
            _saveables = new List<ISaveableSettings> { bindingsSaveHandler, controlDeviceSaveHandler };
        }

        public List<ISaveableSettings> GetSaveables()
        {
            return _saveables;
        }

        public void ResetToDefaults()
        {
            InputRebinder.ResetToDefaults();
            ControlDeviceSettings.ResetToDefaults();
        }

        public bool AllSettingsDefault()
        {
            return InputRebinder.IsDefaultSettings() && ControlDeviceSettings.IsDefaultSettings();
        }
    }
}
