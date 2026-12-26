// PORTED_CLASS: Assets.Core.Any.BuildExtensions.BuildEmbeddedContent
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace Assets.Core.Any.BuildExtensions
{
    public static class BuildEmbeddedContent
    {
        public const string StreamingAssetsFolder = "LocalBuild";
        public const string ConfigFileName = "ldoez_config.bytes";
        public const string ReferencesFileName = "references.bytes";
        public const string OfflineServerReferencesFileName = "offline_server_references.zip";
        private static Dictionary<string, byte[]> _offlineServerFiles;

        // PORTED_RVA: 0x5347720
        public static byte[] Config { get; private set; }

        // PORTED_RVA: 0x53477b8
        public static byte[] References { get; private set; }

        // PORTED_RVA: 0x5347850
        public static bool HasOfflineServerReferences => _offlineServerFiles != null;

        // PORTED_RVA: 0x53478a0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Config = null;
            References = null;
            _offlineServerFiles = null;
        }

        // PORTED_RVA: 0x534795c
        public static void SetConfigAndReferences(byte[] config, byte[] references)
        {
            Config = config;
            References = references;
        }

        // PORTED_RVA: 0x53479e4
        public static void SetOfflineServerReferences(byte[] zip)
        {
            Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();
            using (MemoryStream ms = new MemoryStream(zip))
            using (ZipArchive archive = new ZipArchive(ms, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    using (Stream stream = entry.Open())
                    using (MemoryStream entryMs = new MemoryStream())
                    {
                        stream.CopyTo(entryMs);
                        files[entry.FullName] = entryMs.ToArray();
                    }
                }
            }

            _offlineServerFiles = files;
        }

        // PORTED_RVA: 0x5348074
        public static bool TryGetOfflineServerFile(string relativePath, out byte[] data)
        {
            data = null;
            if (_offlineServerFiles == null)
            {
                return false;
            }

            return _offlineServerFiles.TryGetValue(relativePath, out data);
        }
    }
}
