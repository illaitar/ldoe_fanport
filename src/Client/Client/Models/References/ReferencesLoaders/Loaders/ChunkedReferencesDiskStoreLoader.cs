// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.ChunkedReferencesDiskStoreLoader

using System;
using System.Collections.Generic;
using System.IO;
using Client.Models.References.ReferencesLoaders.Helpers;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    internal static class ChunkedReferencesDiskStoreLoader
    {
        private static ReferencesDiskStore _currentStore;

        // PORTED_RVA: 0x4b41bbc
        public static bool TryBuildRepositoriesFromDiskStore(byte[] encryptedBytes, string decompressedPath, string indexPath, out IDictionary<string, object> repositories, out bool isFormatMismatch, out string error, string logContext = null)
        {
            repositories = null;
            isFormatMismatch = false;
            error = null;
            ReferencesDiskStore store = null;
            try
            {
                _currentStore?.Dispose();
                _currentStore = null;
                EnsureDiskCache(encryptedBytes, decompressedPath, indexPath);
                store = new ReferencesDiskStore(decompressedPath, indexPath);
                repositories = BuildRepositoriesFromDiskStore(store);
                _currentStore = store;
                return true;
            }
            catch (Exception ex)
            {
                store?.Dispose();
                isFormatMismatch = IsFormatMismatch(ex);
                error = ex.ToString();
                if (!string.IsNullOrEmpty(logContext))
                {
                    _ = " for " + logContext;
                }
                return false;
            }
        }

        public static void ReleaseStartupCaches()
        {
            if (_currentStore != null)
            {
                _currentStore.OptimizeForLocationsOnly();
                _currentStore.ClearProxyBoxCaches();
            }
        }

        // PORTED_RVA: 0x4b41df8
        private static void EnsureDiskCache(byte[] encryptedBytes, string decompressedPath, string indexPath)
        {
            if (!IsDiskCacheValid(decompressedPath, indexPath))
            {
                ReferencesDiskCacheBuilder.Build(encryptedBytes, decompressedPath, indexPath);
            }
        }

        // PORTED_RVA: 0x4b423ec
        private static bool IsDiskCacheValid(string decompressedPath, string indexPath)
        {
            try
            {
                if (!File.Exists(decompressedPath) || !File.Exists(indexPath))
                {
                    return false;
                }
                FileInfo decInfo = new FileInfo(decompressedPath);
                FileInfo idxInfo = new FileInfo(indexPath);
                return decInfo.Exists && idxInfo.Exists && decInfo.Length > 0 && idxInfo.Length > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x4b41e44
        private static IDictionary<string, object> BuildRepositoriesFromDiskStore(ReferencesDiskStore store)
        {
            Dictionary<string, object> repositories = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (string key in store.RootKeys)
            {
                if (!string.IsNullOrEmpty(key))
                {
                    if (store.TryCreateLazyRootNode(key, out ILazyRepositoryNode lazyNode))
                    {
                        repositories[key] = lazyNode;
                    }
                    else
                    {
                        repositories[key] = store.CreateLazySingleRootNode(key);
                    }
                }
            }
            return repositories;
        }

        // PORTED_RVA: 0x4b42238
        private static bool IsFormatMismatch(Exception ex)
        {
            if (ex == null)
            {
                return false;
            }
            if (ex is InvalidDataException ||
                ex is NotSupportedException ||
                ex is EndOfStreamException ||
                ex is IndexOutOfRangeException ||
                ex is ArgumentOutOfRangeException)
            {
                return true;
            }
            if (ex is InvalidOperationException && string.Equals(ex.Message, "Different decompressed length.", StringComparison.Ordinal))
            {
                return true;
            }
            return false;
        }
    }
}
