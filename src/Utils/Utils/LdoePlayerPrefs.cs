// PORTED_CLASS: Utils.LdoePlayerPrefs
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils
{
    public class LdoePlayerPrefs
    {
        private static global::System.Collections.Generic.Dictionary<string, object> _localData;
        private static bool _isLocalData;
        private const string _lastKnownPrefsUid = "last_known_prefs_uid";

        // PORTED_RVA: 0x9e6ec2c
        // PORTED_RVA: 0x9e6ed1c
        public static event global::System.Action<string, object> ValueChanged;

        // PORTED_RVA: 0x9e6ee0c
        // PORTED_RVA: 0x9e6ef00
        public static event global::System.Action<string> ValueRemoved;

        // PORTED_RVA: 0x9e6eff4
        public static bool IsLocalData
        {
            get => _isLocalData;
        }

        // PORTED_RVA: 0x9e6ff50
        static LdoePlayerPrefs()
        {
            _localData = new global::System.Collections.Generic.Dictionary<string, object>();
            _isLocalData = false;
        }

        // PORTED_RVA: 0x9e6e83c
        public static void SetLocalData()
        {
            _isLocalData = true;
        }

        // PORTED_RVA: 0x9e6f04c
        public static void SetInt(string key, int value)
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.SetInt(key, value);
            }
            else
            {
                _localData[key] = value;
            }
            ValueChanged?.Invoke(key, value);
        }

        // PORTED_RVA: 0x9e6f180
        public static void Save()
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.Save();
            }
        }

        // PORTED_RVA: 0x9e6f1ec
        public static int GetInt(string key, int defaultValue = 0)
        {
            if (!_isLocalData)
            {
                return global::UnityEngine.PlayerPrefs.GetInt(key, defaultValue);
            }
            if (_localData.TryGetValue(key, out object value))
            {
                return (int)value;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x9e6f2f8
        public static void SetString(string key, string value)
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.SetString(key, value);
            }
            else
            {
                _localData[key] = value;
            }
            ValueChanged?.Invoke(key, value);
        }

        // PORTED_RVA: 0x9e6f400
        public static string GetString(string key, string defaultValue = "")
        {
            if (!_isLocalData)
            {
                return global::UnityEngine.PlayerPrefs.GetString(key, defaultValue);
            }
            if (_localData.TryGetValue(key, out object value))
            {
                return (string)value;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x9e6f500
        public static void DeleteKey(string key)
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.DeleteKey(key);
            }
            else
            {
                _localData.Remove(key);
            }
            ValueRemoved?.Invoke(key);
        }

        // PORTED_RVA: 0x9e6f5ec
        public static bool HasKey(string key)
        {
            if (!_isLocalData)
            {
                return global::UnityEngine.PlayerPrefs.HasKey(key);
            }
            return _localData.ContainsKey(key);
        }

        // PORTED_RVA: 0x9e6f69c
        public static void DeleteAll()
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.DeleteAll();
            }
            else
            {
                _localData.Clear();
            }
        }

        // PORTED_RVA: 0x9e6f740
        public static byte[] GetBytes(string key)
        {
            return global::System.Text.Encoding.UTF8.GetBytes(GetString(key, ""));
        }

        // PORTED_RVA: 0x9e6f7dc
        public static void SetBytes(string key, byte[] value)
        {
            SetString(key, global::System.Text.Encoding.UTF8.GetString(value));
        }

        // PORTED_RVA: 0x9e6f864
        public static void SetLong(string key, long value)
        {
            SetInt(key + "_long1", (int)value);
            SetInt(key + "_long2", (int)(value >> 32));
            ValueChanged?.Invoke(key, value);
        }

        // PORTED_RVA: 0x9e6f970
        public static long GetLong(string key, long defaultValue = 0L)
        {
            uint low = (uint)GetInt(key + "_long1", (int)defaultValue);
            long high = (long)GetInt(key + "_long2", (int)(defaultValue >> 32));
            return low | (high << 32);
        }

        // PORTED_RVA: 0x9e6fa3c
        public static void SetFloat(string key, float value)
        {
            if (!_isLocalData)
            {
                global::UnityEngine.PlayerPrefs.SetFloat(key, value);
            }
            else
            {
                _localData[key] = value;
            }
            ValueChanged?.Invoke(key, value);
        }

        // PORTED_RVA: 0x9e6fb78
        public static float GetFloat(string key, float defaultValue = 0f)
        {
            if (!_isLocalData)
            {
                return global::UnityEngine.PlayerPrefs.GetFloat(key, defaultValue);
            }
            if (_localData.TryGetValue(key, out object value))
            {
                return (float)value;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x9e6fc84
        public static void SetBool(string key, bool value)
        {
            SetInt(key, global::System.Convert.ToInt32(value));
        }

        // PORTED_RVA: 0x9e6fd20
        public static bool GetBool(string key, bool defaultValue = false)
        {
            return GetInt(key, global::System.Convert.ToInt32(defaultValue)) > 0;
        }

        // PORTED_RVA: 0x9e6fe24
        public static string GetLastKnownUid(string defaultValue = "")
        {
            return GetString(_lastKnownPrefsUid, defaultValue);
        }

        // PORTED_RVA: 0x9e6fe90
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            ValueChanged = null;
            ValueRemoved = null;
            _localData.Clear();
            _isLocalData = false;
        }

        // PORTED_RVA: 0x9e6ff48
        public LdoePlayerPrefs()
        {
        }
    }
}
