// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.LocalCacheConfigLoader

using System.IO;
using Assets.Core.Manager;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class LocalCacheConfigLoader
    {
        private static readonly string _cachePath;
        private static readonly string _dataPath;

        // PORTED_RVA: 0x4b449b4
        static LocalCacheConfigLoader()
        {
            _cachePath = Application.persistentDataPath + "/ConfigCache/";
            _dataPath = Application.dataPath + "/References/ldoez_config.json";
        }

        // PORTED_RVA: 0x4b449ac
        public LocalCacheConfigLoader()
        {
        }

        // PORTED_RVA: 0x4b444ec
        public byte[] Load()
        {
            long lastTs = GetLastChangeTs(_dataPath);
            return GetRawConfigBytTs(lastTs);
        }

        // PORTED_RVA: 0x4b445d0
        private byte[] GetRawConfigBytTs(long lastTs)
        {
            string path = string.Format("{0}{1}", _cachePath, lastTs);
            if (lastTs == 0 || !File.Exists(path))
            {
                return CreateCacheAndLoad(lastTs);
            }
            return File.ReadAllBytes(path);
        }

        // PORTED_RVA: 0x4b446ac
        private byte[] CreateCacheAndLoad(long lastTs)
        {
            byte[] data = DataUtility.Compress(File.ReadAllBytes(_dataPath), CompressAlgorithm.GZip);
            SaveToCache(data, lastTs);
            return data;
        }

        // PORTED_RVA: 0x4b44760
        private void SaveToCache(byte[] data, long lastTs)
        {
            ClearCachedReferences();
            if (!Directory.Exists(_cachePath))
            {
                Directory.CreateDirectory(_cachePath);
            }
            File.WriteAllBytes(string.Format("{0}{1}", _cachePath, lastTs), data);
        }

        // PORTED_RVA: 0x4b448f4
        private static void RemoveAllFiles(string cachePath)
        {
            foreach (FileInfo file in new DirectoryInfo(cachePath).GetFiles())
            {
                file.Delete();
            }
        }

        // PORTED_RVA: 0x4b44554
        private long GetLastChangeTs(string configPath)
        {
            return File.GetLastWriteTimeUtc(configPath).Ticks;
        }

        // PORTED_RVA: 0x4b44868
        private static void ClearCachedReferences()
        {
            if (Directory.Exists(_cachePath))
            {
                RemoveAllFiles(_cachePath);
            }
        }
    }
}
