// PORTED_CLASS: Assets.Core.Any.Addressable.BundleLoader
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Assets.Core.Any.Addressable
{
    public sealed class BundleLoader
    {
        private readonly Dictionary<string, (AsyncOperationHandle, int)> _handles = new Dictionary<string, (AsyncOperationHandle, int)>();

        // PORTED_RVA: 0x534ad7c
        public string ID { get; }

        // PORTED_RVA: 0x534ad84
        public BundleLoader(string id = "")
        {
            ID = id;
        }

        // PORTED_RVA: 0x65c3980
        public T Get<T>(string key) where T : UnityEngine.Object
        {
            for (int i = 0; i < 3; i++)
            {
                (bool ok, T result) = InnerGet<T>(key);
                if (ok)
                {
                    return result;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x65c45a0
        private (bool, T) InnerGet<T>(string key) where T : UnityEngine.Object
        {
            AsyncOperationHandle handler = GetLoadHandler<T>(key);
            if (!handler.IsDone)
            {
                handler.WaitForCompletion();
            }
            if (handler.IsValid() && handler.Status != AsyncOperationStatus.Failed)
            {
                if (handler.OperationException != null)
                {
                    ReleaseAsset(key, true);
                    throw handler.OperationException;
                }
                T result = handler.Result as T;
                if (result != null)
                {
                    return (true, result);
                }
            }
            ReleaseAsset(key, true);
            return (false, null);
        }

        // PORTED_RVA: 0x534ae20
        [Conditional("UNITY_EDITOR")]
        private static void AnalyzeStackTrace()
        {
            StackFrame[] frames = new StackTrace().GetFrames();
            if (frames != null)
            {
                _ = frames.Last().GetMethod().Name == "Awake";
            }
        }

        // PORTED_RVA: 0x65c3a7c
        public async IAwaiter<T> GetAsync<T>(string key, Action<string, T> completeCallback = null) where T : UnityEngine.Object
        {
            for (int i = 0; i < 3; i++)
            {
                (bool ok, T result) = await InnerGetAsync<T>(key);
                if (ok)
                {
                    completeCallback?.Invoke(key, result);
                    return result;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x65c3b50
        public IList<T> GetAtlas<T>(string key) where T : UnityEngine.Object
        {
            AsyncOperationHandle handler = GetLoadAtlasHandler<T>(key);
            if (!handler.IsDone)
            {
                handler.WaitForCompletion();
            }
            return GetAtlasResult<T>(key, handler);
        }

        // PORTED_RVA: 0x65c3bec
        public async IAwaiter<IList<T>> GetAtlasAsync<T>(string key) where T : UnityEngine.Object
        {
            AsyncOperationHandle handler = GetLoadAtlasHandler<T>(key);
            if (!handler.IsDone)
            {
                await handler.Task.ContinueInMainThread();
            }
            return GetAtlasResult<T>(key, handler);
        }

        // PORTED_RVA: 0x534aef0
        public async Task<bool> CheckExists(string key)
        {
            AsyncOperationHandle<IList<IResourceLocation>> handle = Addressables.LoadResourceLocationsAsync(key);
            try
            {
                IList<IResourceLocation> locations = await handle.Task;
                return locations != null && locations.Count > 0;
            }
            finally
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }
        }

        // PORTED_RVA: 0x65c4744
        private async IAwaiter<(bool, T)> InnerGetAsync<T>(string key) where T : UnityEngine.Object
        {
            AsyncOperationHandle handler = GetLoadHandler<T>(key);
            if (!handler.IsDone)
            {
                await handler.Task.ContinueInMainThread();
            }
            if (!handler.IsValid() || handler.Status == AsyncOperationStatus.Failed)
            {
                ReleaseAsset(key, true);
                return (false, null);
            }
            if (handler.OperationException != null)
            {
                ReleaseAsset(key, true);
                throw handler.OperationException;
            }
            T result = handler.Result as T;
            if (result == null)
            {
                ReleaseAsset(key, true);
                return (false, null);
            }
            return (true, result);
        }

        // PORTED_RVA: 0x65c3ca8
        private IList<T> GetAtlasResult<T>(string key, AsyncOperationHandle handler) where T : UnityEngine.Object
        {
            if (!handler.IsValid() || handler.Status == AsyncOperationStatus.Failed || handler.OperationException != null)
            {
                Exception exception = handler.IsValid() && handler.OperationException != null
                    ? handler.OperationException
                    : CreateLoadException<T>(key, handler);
                ReleaseCollection(key, true);
                throw exception;
            }
            if (handler.Result is IList<T> list)
            {
                return list;
            }
            ReleaseCollection(key, true);
            throw CreateLoadException<T>(key, handler);
        }

        // PORTED_RVA: 0x534affc
        public bool IsLoaded(string key)
        {
            return _handles.TryGetValue(key, out (AsyncOperationHandle, int) entry)
                && entry.Item1.IsValid()
                && entry.Item1.IsDone;
        }

        // PORTED_RVA: 0x65c4800
        public bool TryGetLoaded<T>(string key, out T result) where T : UnityEngine.Object
        {
            result = null;
            if (!_handles.TryGetValue(key, out (AsyncOperationHandle, int) entry)
                || !entry.Item1.IsValid()
                || !entry.Item1.IsDone
                || entry.Item1.Status != AsyncOperationStatus.Succeeded
                || entry.Item1.OperationException != null)
            {
                return false;
            }
            result = entry.Item1.Result as T;
            return result != null;
        }

        // PORTED_RVA: 0x65c446c
        public T GetLoadedOrGet<T>(string key) where T : UnityEngine.Object
        {
            if (TryGetLoaded(key, out T result))
            {
                if (_handles.TryGetValue(key, out (AsyncOperationHandle, int) entry))
                {
                    _handles[key] = (entry.Item1, entry.Item2 + 1);
                }
                return result;
            }
            return Get<T>(key);
        }

        // PORTED_RVA: 0x534b098
        public IReadOnlyList<string> GetDebugHandleSnapshot()
        {
            return _handles
                .OrderBy(h => h.Key)
                .Select(h =>
                {
                    bool valid = h.Value.Item1.IsValid();
                    string status = valid ? h.Value.Item1.Status.ToString() : "Invalid";
                    return string.Format(
                        "{0} | refs={1} | valid={2} | done={3} | status={4}",
                        h.Key,
                        h.Value.Item2,
                        valid,
                        h.Value.Item1.IsDone,
                        status);
                })
                .ToList();
        }

        // PORTED_RVA: 0x65c420c
        private AsyncOperationHandle GetLoadHandler<T>(string key) where T : UnityEngine.Object
        {
            if (_handles.TryGetValue(key, out (AsyncOperationHandle, int) entry))
            {
                if (entry.Item1.IsValid())
                {
                    _handles[key] = (entry.Item1, entry.Item2 + 1);
                    return entry.Item1;
                }
                _handles.Remove(key);
            }
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
            _handles.Add(key, (handle, 1));
            return handle;
        }

        // PORTED_RVA: 0x65c3e7c
        private AsyncOperationHandle GetLoadAtlasHandler<T>(string key) where T : UnityEngine.Object
        {
            string collectionKey = GetCollectionHandleKey(key);
            if (_handles.TryGetValue(collectionKey, out (AsyncOperationHandle, int) entry))
            {
                if (entry.Item1.IsValid())
                {
                    _handles[collectionKey] = (entry.Item1, entry.Item2 + 1);
                    return entry.Item1;
                }
                _handles.Remove(collectionKey);
            }
            AsyncOperationHandle<IList<T>> handle = Addressables.LoadAssetsAsync<T>(key, _ => { });
            _handles.Add(collectionKey, (handle, 1));
            return handle;
        }

        // PORTED_RVA: 0x534b26c
        private static string GetCollectionHandleKey(string key)
        {
            return key + "#collection";
        }

        // PORTED_RVA: 0x65c3700
        private static Exception CreateLoadException<T>(string key, AsyncOperationHandle handler)
        {
            string status = handler.IsValid() ? handler.Status.ToString() : "Invalid";
            return new Exception(string.Format("Unable to load asset of type {0} from location {1}. Status: {2}.", typeof(T), key, status));
        }

        // PORTED_RVA: 0x534b2b8
        public void ReleaseAsset(string key, bool forceRelease = false)
        {
            if (!_handles.TryGetValue(key, out (AsyncOperationHandle, int) entry))
            {
                return;
            }
            if (!forceRelease && entry.Item2 > 1)
            {
                _handles[key] = (entry.Item1, entry.Item2 - 1);
                return;
            }
            if (entry.Item1.IsValid())
            {
                Addressables.Release(entry.Item1);
            }
            _handles.Remove(key);
        }

        // PORTED_RVA: 0x534b44c
        public void ReleaseCollection(string key, bool forceRelease = false)
        {
            ReleaseAsset(GetCollectionHandleKey(key), forceRelease);
        }

        // PORTED_RVA: 0x65c3e10
        public T GetComponent<T>(string key) where T : Component
        {
            return Get<GameObject>(key).GetComponent<T>();
        }

        // PORTED_RVA: 0x534b47c
        public void ReleaseAll()
        {
            foreach (KeyValuePair<string, (AsyncOperationHandle, int)> pair in _handles)
            {
                if (pair.Value.Item1.IsValid())
                {
                    Addressables.Release(pair.Value.Item1);
                }
            }
            _handles.Clear();
        }

        // PORTED_RVA: 0x534b660
        public void ReleaseOnlyUnused()
        {
            using (_handles.Where(h => h.Value.Item1.IsValid() && h.Value.Item2 == 0).ToListFromPool(out List<KeyValuePair<string, (AsyncOperationHandle, int)>> list))
            {
                foreach (KeyValuePair<string, (AsyncOperationHandle, int)> pair in list)
                {
                    _handles.Remove(pair.Key);
                    Addressables.Release(pair.Value);
                }
            }
        }
    }
}
