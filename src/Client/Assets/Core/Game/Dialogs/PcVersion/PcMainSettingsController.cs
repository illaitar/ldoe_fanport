// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcMainSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcMainSettingsController
    {
        private readonly PcMainSettingsContainer _container;
        private readonly GameManager _manager;
        private readonly PcSettingsModels _settingsModels;
        private readonly GraphicsSettingsController _graphicsSettings;
        private readonly AudioSettingsController _audioSettings;
        private readonly LanguageSettingsController _languageSettings;
        private readonly string _confirmActionModalDialogId;

        // PORTED_RVA: 0x4f00284
        public PcMainSettingsController(
            GameManager manager,
            PcSettingsModels settingsModels,
            PcMainSettingsContainer container,
            PcViewMainSettingsDescription description,
            string confirmActionModalDialogId)
        {
            _container = container;
            _manager = manager;
            _settingsModels = settingsModels;
            _confirmActionModalDialogId = confirmActionModalDialogId;
            _graphicsSettings = new GraphicsSettingsController(
                manager,
                settingsModels.GraphicsSettings,
                container.GraphicsSettingsContainer,
                description.ViewGraphicsSettingsDescription);
            _audioSettings = new AudioSettingsController(
                manager,
                settingsModels.AudioSettings,
                container.AudioSettingsContainer,
                description.AudioSettingsDescription);
            _languageSettings = new LanguageSettingsController(
                manager,
                settingsModels.LanguageSettings,
                container.LanguageSettingsContainer);

            _graphicsSettings.Changed += OnSettingsChanged;
            _audioSettings.Changed += OnSettingsChanged;
            _languageSettings.Changed += OnSettingsChanged;
        }

        // PORTED_RVA: 0x4f0057c
        public void Init()
        {
            _graphicsSettings.Init();
            _audioSettings.Init();
            _languageSettings.Init();
            _container.ResetToDefaultsButton.onClick.AddListener(OnResetToDefaultsButtonPressed);
            _container.ResetToDefaultsButton.interactable = !_settingsModels.AllSettingsDefault();
        }

        // PORTED_RVA: 0x4f00690
        private void OnResetToDefaultsButtonPressed()
        {
            PauseMenuConfirmModalDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<PauseMenuConfirmModalDialogController>(_confirmActionModalDialogId);
            dialog.Setup(_manager.References.PcPauseMenuDialogDescription.SettingsDescription.ResetToDefaultsDialogDescription, ResetToDefaults);
            dialog.Show();
        }

        // PORTED_RVA: 0x4f007bc
        private void OnSettingsChanged()
        {
            _container.ResetToDefaultsButton.interactable = !_settingsModels.AllSettingsDefault();
        }

        // PORTED_RVA: 0x4f007fc
        private void ResetToDefaults()
        {
            _graphicsSettings.ResetToDefaults();
            _audioSettings.ResetToDefaults();
            _languageSettings.ResetToDefaults();
            _container.ResetToDefaultsButton.interactable = !_settingsModels.AllSettingsDefault();
        }

        // PORTED_RVA: 0x4f00888
        public void Dispose()
        {
            _graphicsSettings.Dispose();
            _audioSettings.Dispose();
            _languageSettings.Dispose();
            _graphicsSettings.Changed -= OnSettingsChanged;
            _audioSettings.Changed -= OnSettingsChanged;
            _languageSettings.Changed -= OnSettingsChanged;
        }
    }
}
