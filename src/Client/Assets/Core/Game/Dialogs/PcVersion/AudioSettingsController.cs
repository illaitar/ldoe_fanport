// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.AudioSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;
using TMPro;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class AudioSettingsController : PcSettingsModuleBase
    {
        private readonly AudioSettingsContainer _container;
        private readonly PcViewAudioSettingsDescription _description;
        private readonly PcAudioSettingsProxy _audioSettingsModel;

        // PORTED_RVA: 0x4efe3cc
        public AudioSettingsController(
            GameManager manager,
            PcAudioSettingsProxy audioSettings,
            AudioSettingsContainer container,
            PcViewAudioSettingsDescription description)
            : base(manager)
        {
            _container = container;
            _description = description;
            _audioSettingsModel = audioSettings;
        }

        // PORTED_RVA: 0x4efe470
        protected override void OnInit()
        {
            _container.MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChange);
            _container.SoundVolumeSlider.onValueChanged.AddListener(OnSoundVolumeChange);
            _container.MusicVolumeSlider.value = _audioSettingsModel.GetMusicVolume();
            _container.SoundVolumeSlider.value = _audioSettingsModel.GetSoundVolume();
            SetPercentageText(_container.MusicVolumePercentage, _container.MusicVolumeSlider.value);
            SetPercentageText(_container.SoundVolumePercentage, _container.SoundVolumeSlider.value);
        }

        // PORTED_RVA: 0x4efe6c0
        private void OnSoundVolumeChange(float sliderValue)
        {
            _audioSettingsModel.SetSoundVolume(sliderValue, _description.SoundFadeTime);
            SetPercentageText(_container.SoundVolumePercentage, sliderValue);
            CallChanged();
        }

        // PORTED_RVA: 0x4efe74c
        private void OnMusicVolumeChange(float sliderValue)
        {
            _audioSettingsModel.SetMusicVolume(sliderValue, _description.MusicFadeTime);
            SetPercentageText(_container.MusicVolumePercentage, sliderValue);
            CallChanged();
        }

        // PORTED_RVA: 0x4efe63c
        private void SetPercentageText(CustomText text, float normalizedSliderValue)
        {
            text.text = (normalizedSliderValue * 100f).ToString("0");
        }

        // PORTED_RVA: 0x4efe7bc
        protected override void OnResetToDefaults()
        {
            _audioSettingsModel.ResetToDefaults();
            float soundVolume = _audioSettingsModel.GetSoundVolume();
            float musicVolume = _audioSettingsModel.GetMusicVolume();
            SetPercentageText(_container.SoundVolumePercentage, soundVolume);
            SetPercentageText(_container.MusicVolumePercentage, soundVolume);
            _container.SoundVolumeSlider.value = soundVolume;
            _container.MusicVolumeSlider.value = musicVolume;
        }

        // PORTED_RVA: 0x4efe87c
        protected override void OnDispose()
        {
        }
    }
}
