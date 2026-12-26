// PORTED_CLASS: Assets.Core.Models.PcSettings.PcAudioSettingsSaveHandler
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.PcSettings
{
    public class PcAudioSettingsSaveHandler : ISaveableSettings
    {
        private readonly PcAudioSettingsProxy _audioSettings;
        private const string _soundVolumeKey = "sound_volume";
        private const string _musicVolumeKey = "music_volume";

        // PORTED_RVA: 0x5cbbb98
        public string SaveNodeName => "audio";

        // PORTED_RVA: 0x5cbbbd8
        public PcAudioSettingsSaveHandler(PcAudioSettingsProxy audioSettings)
        {
            _audioSettings = audioSettings;
        }

        // PORTED_RVA: 0x5cbbc08
        public void Save(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(_soundVolumeKey, _audioSettings.GetSoundVolume());
            writer.NextValue();
            writer.WriteKeyValue(_musicVolumeKey, _audioSettings.GetMusicVolume());
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5cbbea4
        public void Load(IDictionary<string, object> saveDictionary)
        {
            IDictionary<string, object> node = saveDictionary.GetNode(SaveNodeName);
            float soundVolume = node.GetFloat(_soundVolumeKey, -1f);
            float musicVolume = node.GetFloat(_musicVolumeKey, -1f);
            if (!Mathf.Approximately(soundVolume, -1f))
            {
                _audioSettings.SetSoundVolume(soundVolume, 0f);
            }
            if (!Mathf.Approximately(musicVolume, -1f))
            {
                _audioSettings.SetMusicVolume(musicVolume, 0f);
            }
        }
    }
}
