// PORTED_CLASS: Assets.Core.Models.PcSettings.PcAudioSettingsProxy
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings.Descriptions;
using UnityEngine;

namespace Assets.Core.Models.PcSettings
{
    public class PcAudioSettingsProxy
    {
        private readonly SoundManager _soundManager;
        private PcAudioSettingsDescription _description;

        // PORTED_RVA: 0x5cbb928
        public PcAudioSettingsProxy(GameManager manager)
        {
            _soundManager = manager.SoundManager;
            _description = manager.References.PcSettingsConfigDescription.AudioSettingsDescription;
        }

        // PORTED_RVA: 0x5cbb988
        public void SetMusicVolume(float volume, float fadeTime)
        {
            _soundManager.SetOverrideMusicVolume(volume, fadeTime);
        }

        // PORTED_RVA: 0x5cbb9a4
        public void SetSoundVolume(float volume, float fadeTime)
        {
            _soundManager.SetOverrideSoundVolume(volume, fadeTime);
        }

        // PORTED_RVA: 0x5cbb9c0
        public float GetMusicVolume()
        {
            return _soundManager.GetMusicVolume();
        }

        // PORTED_RVA: 0x5cbb9d8
        public float GetSoundVolume()
        {
            return _soundManager.GetSoundVolume();
        }

        // PORTED_RVA: 0x5cbb9f0
        public void ResetToDefaults()
        {
            _soundManager.SetOverrideMusicVolume(_description.DefaultMusicVolume, 0f);
            _soundManager.SetOverrideSoundVolume(_description.DefaultSoundVolume, 0f);
        }

        // PORTED_RVA: 0x5cbba60
        public bool IsDefaultSettings()
        {
            return Mathf.Approximately(_soundManager.GetMusicVolume(), _description.DefaultMusicVolume)
                && Mathf.Approximately(_soundManager.GetSoundVolume(), _description.DefaultSoundVolume);
        }
    }
}
