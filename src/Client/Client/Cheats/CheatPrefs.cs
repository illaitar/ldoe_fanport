// PORTED_CLASS: Client.Cheats.CheatPrefs
using System.Collections.Generic;
using Kefir.Cheats.Options;
using Utils;

namespace Client.Cheats
{
    public static class CheatPrefs
    {
        private static readonly Dictionary<string, int> _ints;
        private static readonly Dictionary<string, float> _floats;
        private static readonly Dictionary<string, string> _strings;

        // PORTED_RVA: 0x5351208
        private static bool IsPersisting => CheatOptionsRegistry.Default.PersistChanges;

        // PORTED_RVA: 0x535126c
        static CheatPrefs()
        {
            _ints = new Dictionary<string, int>();
            _floats = new Dictionary<string, float>();
            _strings = new Dictionary<string, string>();
            CheatOptionsRegistry.Default.PersistenceChanged += OnPersistenceChanged;
        }

        // PORTED_RVA: 0x5351448
        public static int GetInt(string key, int defaultValue = 0)
        {
            if (_ints.TryGetValue(key, out int value))
            {
                return value;
            }
            return LdoePlayerPrefs.GetInt(key, defaultValue);
        }

        // PORTED_RVA: 0x5351520
        public static float GetFloat(string key, float defaultValue = 0f)
        {
            if (_floats.TryGetValue(key, out float value))
            {
                return value;
            }
            return LdoePlayerPrefs.GetFloat(key, defaultValue);
        }

        // PORTED_RVA: 0x53515f8
        public static string GetString(string key, string defaultValue = "")
        {
            if (_strings.TryGetValue(key, out string value))
            {
                return value;
            }
            return LdoePlayerPrefs.GetString(key, defaultValue);
        }

        // PORTED_RVA: 0x53516d0
        public static void SetInt(string key, int value)
        {
            if (IsPersisting)
            {
                LdoePlayerPrefs.SetInt(key, value);
                LdoePlayerPrefs.Save();
                return;
            }
            _ints[key] = value;
        }

        // PORTED_RVA: 0x53517c0
        public static void SetFloat(string key, float value)
        {
            if (IsPersisting)
            {
                LdoePlayerPrefs.SetFloat(key, value);
                LdoePlayerPrefs.Save();
                return;
            }
            _floats[key] = value;
        }

        // PORTED_RVA: 0x53518b0
        public static void SetString(string key, string value)
        {
            if (IsPersisting)
            {
                LdoePlayerPrefs.SetString(key, value);
                LdoePlayerPrefs.Save();
                return;
            }
            _strings[key] = value;
        }

        // PORTED_RVA: 0x53519a0
        private static void OnPersistenceChanged()
        {
            if (!IsPersisting)
            {
                return;
            }
            _ints.Clear();
            _floats.Clear();
            _strings.Clear();
        }
    }
}
