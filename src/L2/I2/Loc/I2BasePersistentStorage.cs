// PORTED_CLASS: I2.Loc.I2BasePersistentStorage
using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace I2.Loc
{
    public abstract class I2BasePersistentStorage
    {
        // PORTED_RVA: 0x8c68c78
        public virtual void SetSetting_String(string key, string value)
        {
            try
            {
                int length = value.Length;
                if (length <= 8000)
                {
                    PlayerPrefs.SetString(key, value);
                    return;
                }
                int num = Mathf.CeilToInt((float)length / 8000f);
                for (int i = 0; i < num; i++)
                {
                    int num2 = 8000 * i;
                    PlayerPrefs.SetString(string.Format("[I2split]{0}{1}", i, key), value.Substring(num2, Mathf.Min(8000, length - num2)));
                }
                PlayerPrefs.SetString(key, "[$I2#@div$]" + num);
            }
            catch (Exception)
            {
                Debug.LogError("Error saving PlayerPrefs " + key);
            }
        }

        // PORTED_RVA: 0x8c68f2c
        public virtual string GetSetting_String(string key, string defaultValue)
        {
            try
            {
                string text = PlayerPrefs.GetString(key, defaultValue);
                if (!string.IsNullOrEmpty(text) && text.StartsWith("[I2split]", StringComparison.Ordinal))
                {
                    int num = int.Parse(text.Substring("[I2split]".Length), CultureInfo.InvariantCulture);
                    text = "";
                    for (int i = 0; i < num; i++)
                    {
                        text += PlayerPrefs.GetString(string.Format("[I2split]{0}{1}", i, key), "");
                    }
                }
                return text;
            }
            catch (Exception)
            {
                Debug.LogError("Error loading PlayerPrefs " + key);
                return defaultValue;
            }
        }

        // PORTED_RVA: 0x8c691c4
        public virtual void DeleteSetting(string key)
        {
            try
            {
                string @string = PlayerPrefs.GetString(key, null);
                if (!string.IsNullOrEmpty(@string) && @string.StartsWith("[I2split]", StringComparison.Ordinal))
                {
                    int num = int.Parse(@string.Substring("[I2split]".Length), CultureInfo.InvariantCulture);
                    for (int i = 0; i < num; i++)
                    {
                        PlayerPrefs.DeleteKey(string.Format("[I2split]{0}{1}", i, key));
                    }
                }
                PlayerPrefs.DeleteKey(key);
            }
            catch (Exception)
            {
                Debug.LogError("Error deleting PlayerPrefs " + key);
            }
        }

        // PORTED_RVA: 0x8c69418
        public virtual void ForceSaveSettings()
        {
            PlayerPrefs.Save();
        }

        // PORTED_RVA: 0x8c69420
        public virtual bool HasSetting(string key)
        {
            return PlayerPrefs.HasKey(key);
        }

        // PORTED_RVA: 0x8c6942c
        public virtual bool CanAccessFiles()
        {
            return true;
        }

        // PORTED_RVA: 0x8c69434
        private string UpdateFilename(PersistentStorage.eFileType fileType, string fileName)
        {
            switch (fileType)
            {
                case PersistentStorage.eFileType.Persistent:
                    fileName = Application.persistentDataPath + "/" + fileName;
                    break;
                case PersistentStorage.eFileType.Temporal:
                    fileName = Application.temporaryCachePath + "/" + fileName;
                    break;
                case PersistentStorage.eFileType.Streaming:
                    fileName = Application.streamingAssetsPath + "/" + fileName;
                    break;
            }
            return fileName;
        }

        // PORTED_RVA: 0x8c69520
        public virtual bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
        {
            if (!CanAccessFiles())
            {
                return false;
            }
            try
            {
                fileName = UpdateFilename(fileType, fileName);
                File.WriteAllText(fileName, data, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                if (logExceptions)
                {
                    Debug.LogError("Error saving file '" + fileName + "'\n" + ex);
                }
                return false;
            }
        }

        // PORTED_RVA: 0x8c69694
        public virtual string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (!CanAccessFiles())
            {
                return null;
            }
            try
            {
                fileName = UpdateFilename(fileType, fileName);
                return File.ReadAllText(fileName, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                if (logExceptions)
                {
                    Debug.LogError("Error loading file '" + fileName + "'\n" + ex);
                }
                return null;
            }
        }

        // PORTED_RVA: 0x8c697fc
        public virtual bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (!CanAccessFiles())
            {
                return false;
            }
            try
            {
                fileName = UpdateFilename(fileType, fileName);
                File.Delete(fileName);
                return true;
            }
            catch (Exception ex)
            {
                if (logExceptions)
                {
                    Debug.LogError("Error deleting file '" + fileName + "'\n" + ex);
                }
                return false;
            }
        }

        // PORTED_RVA: 0x8c69958
        public virtual bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (!CanAccessFiles())
            {
                return false;
            }
            try
            {
                fileName = UpdateFilename(fileType, fileName);
                return File.Exists(fileName);
            }
            catch (Exception ex)
            {
                if (logExceptions)
                {
                    Debug.LogError("Error requesting file '" + fileName + "'\n" + ex);
                }
                return false;
            }
        }

        // PORTED_RVA: 0x8c69ab4
        protected I2BasePersistentStorage()
        {
        }
    }
}
