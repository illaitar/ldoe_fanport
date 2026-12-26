// PORTED_CLASS: I2.Loc.PersistentStorage
namespace I2.Loc
{
    public static class PersistentStorage
    {
        public enum eFileType
        {
            Raw = 0,
            Persistent = 1,
            Temporal = 2,
            Streaming = 3,
        }

        private static I2CustomPersistentStorage mStorage;

        // PORTED_RVA: 0x8c684e4
        public static void SetSetting_String(string key, string value)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            mStorage.SetSetting_String(key, value);
        }

        // PORTED_RVA: 0x8c685b0
        public static string GetSetting_String(string key, string defaultValue)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.GetSetting_String(key, defaultValue);
        }

        // PORTED_RVA: 0x8c68674
        public static void DeleteSetting(string key)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            mStorage.DeleteSetting(key);
        }

        // PORTED_RVA: 0x8c68728
        public static bool HasSetting(string key)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.HasSetting(key);
        }

        // PORTED_RVA: 0x8c687dc
        public static void ForceSaveSettings()
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            mStorage.ForceSaveSettings();
        }

        // PORTED_RVA: 0x8c68888
        public static bool CanAccessFiles()
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.CanAccessFiles();
        }

        // PORTED_RVA: 0x8c68934
        public static bool SaveFile(eFileType fileType, string fileName, string data, bool logExceptions = true)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.SaveFile(fileType, fileName, data, logExceptions);
        }

        // PORTED_RVA: 0x8c68a10
        public static string LoadFile(eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.LoadFile(fileType, fileName, logExceptions);
        }

        // PORTED_RVA: 0x8c68adc
        public static bool DeleteFile(eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.DeleteFile(fileType, fileName, logExceptions);
        }

        // PORTED_RVA: 0x8c68ba8
        public static bool HasFile(eFileType fileType, string fileName, bool logExceptions = true)
        {
            if (mStorage == null)
            {
                mStorage = new I2CustomPersistentStorage();
            }
            return mStorage.HasFile(fileType, fileName, logExceptions);
        }
    }
}
