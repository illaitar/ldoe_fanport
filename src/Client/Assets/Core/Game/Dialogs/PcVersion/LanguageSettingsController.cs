// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.LanguageSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class LanguageSettingsController : PcSettingsModuleBase
    {
        private readonly LanguageSettingsContainer _container;
        private readonly PcLanguageSettings _languageSettingsModel;

        // PORTED_RVA: 0x4effb78
        public LanguageSettingsController(
            GameManager manager,
            PcLanguageSettings languageSettings,
            LanguageSettingsContainer container)
            : base(manager)
        {
            _container = container;
            _languageSettingsModel = languageSettings;
        }

        // PORTED_RVA: 0x4effbd8
        protected override void OnInit()
        {
            InitLanguagesDropdown(_container);
        }

        // PORTED_RVA: 0x4effbe0
        private void InitLanguagesDropdown(LanguageSettingsContainer container)
        {
            List<string> languages = LocalizationManager.GetAllLanguages();
            int currentIndex = languages.IndexOf(LocalizationManager.CurrentLanguage);
            for (int i = 0; i < languages.Count; i++)
            {
                languages[i] = LocalizationManager.GetTermTranslation(languages[i]);
            }

            container.dropdownController.Dropdown.AddOptions(languages);
            container.dropdownController.Dropdown.value = currentIndex;
            container.dropdownController.Dropdown.onValueChanged.AddListener(OnLanguagesDropdownChanged);
            container.dropdownController.Init();
        }

        // PORTED_RVA: 0x4effe24
        private void OnLanguagesDropdownChanged(int selectedOption)
        {
            List<string> languages = LocalizationManager.GetAllLanguages();
            _languageSettingsModel.SetCurrentLanguage(languages[selectedOption]);
            CallChanged();
        }

        // PORTED_RVA: 0x4effef0
        protected override void OnResetToDefaults()
        {
            _languageSettingsModel.ResetToDefaults();
            List<string> languages = LocalizationManager.GetAllLanguages();
            _container.dropdownController.Dropdown.value = languages.IndexOf(LocalizationManager.CurrentLanguage);
        }

        // PORTED_RVA: 0x4efffb8
        protected override void OnDispose()
        {
            _container.dropdownController.Dispose();
        }
    }
}
