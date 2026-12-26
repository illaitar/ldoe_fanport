// PORTED_CLASS: Assets.Core.Models.PcSettings.PcSettingsSaveManager
using System.Collections.Generic;
using System.IO;
using Assets.Core.Any;
using fastJSON;
using UnityEngine;

namespace Assets.Core.Models.PcSettings
{
    public class PcSettingsSaveManager
    {
        private readonly string _filePath = Application.persistentDataPath + "/pc_settings_save.json";
        private readonly List<ISaveableSettings> _saveables;
        private readonly CustomStringBuilder _stringBuilder;
        private readonly ISerializeWriter _writer;

        // PORTED_RVA: 0x5cbcfe0
        public PcSettingsSaveManager(List<ISaveableSettings> saveables)
        {
            _saveables = saveables;
            _stringBuilder = new CustomStringBuilder(10000);
            _writer = new JsonWriter(_stringBuilder);
        }

        // PORTED_RVA: 0x5cbd41c
        public void SaveSettings()
        {
            _stringBuilder.Clear();
            _writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (ISaveableSettings saveable in _saveables)
            {
                if (needNext)
                {
                    _writer.NextValue();
                }
                _writer.WriteKey(saveable.SaveNodeName);
                saveable.Save(_writer);
                needNext = true;
            }
            _writer.WriteDictionaryEnd();
            string json = JSON.Beautify(_writer.GetString());
            File.WriteAllText(_filePath, json);
        }

        // PORTED_RVA: 0x5cbd10c
        public void LoadSettings()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }
            string json = File.ReadAllText(_filePath);
            IDictionary<string, object> saveDictionary = (IDictionary<string, object>)JSON.Parse(json);
            foreach (ISaveableSettings saveable in _saveables)
            {
                saveable.Load(saveDictionary);
            }
        }

        // PORTED_RVA: 0x5cbd958
        public bool IsFirstLaunch()
        {
            return !File.Exists(_filePath);
        }
    }
}
