// PORTED_CLASS: Assets.Core.Models.PcSettings.PcSettingsModels
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.PcSettings
{
    public class PcSettingsModels
    {
        private readonly GameManager _manager;
        private PcSettingsSaveManager _saveManager;

        // PORTED_RVA: 0x5cbcc44
        public PcGraphicsSettings GraphicsSettings { get; }

        // PORTED_RVA: 0x5cbcc4c
        public PcLanguageSettings LanguageSettings { get; }

        // PORTED_RVA: 0x5cbcc54
        public PcAudioSettingsProxy AudioSettings { get; }

        // PORTED_RVA: 0x5cbcc5c
        public PcShortcutSettingsProxy ShortcutSettings { get; }

        // PORTED_RVA: 0x5cbcc64
        public PcSettingsModels()
        {
            _manager = GameManager.Instance;
            GraphicsSettings = new PcGraphicsSettings(_manager);
            LanguageSettings = new PcLanguageSettings(_manager);
            AudioSettings = new PcAudioSettingsProxy(_manager);
            ShortcutSettings = new PcShortcutSettingsProxy(_manager);
        }

        // PORTED_RVA: 0x5cbce3c
        public void Init()
        {
            InitSaveManager();
        }

        // PORTED_RVA: 0x5cbce40
        private void InitSaveManager()
        {
            List<ISaveableSettings> saveables = new List<ISaveableSettings>();
            saveables.Add(new PcAudioSettingsSaveHandler(AudioSettings));
            saveables.AddRange(_manager.InputController.PcInputSettings.GetSaveables());
            _saveManager = new PcSettingsSaveManager(saveables);
            _saveManager.LoadSettings();
        }

        // PORTED_RVA: 0x5cbd408
        public void SaveAllSettings()
        {
            _saveManager.SaveSettings();
        }

        // PORTED_RVA: 0x5cbd8cc
        public bool AllSettingsDefault()
        {
            return GraphicsSettings.IsDefaultSettings()
                && AudioSettings.IsDefaultSettings()
                && LanguageSettings.IsDefaultSettings()
                && ShortcutSettings.IsDefaultSettings();
        }
    }
}
