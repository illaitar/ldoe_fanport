// PORTED_CLASS: Client.Auth.Storage.UidAuth.CompositeUidAuthStore
using System;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Client.LdoeKeyStore;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Client.Auth.Storage.UidAuth
{
    public class CompositeUidAuthStore : IUidAuthStore
    {
        private static readonly StoreKind[] _readOrder;
        private readonly IUidAuthStore _fileSystemStore;
        private readonly IUidAuthStore _tokenStorageStore;
        private readonly IUidAuthStore _cloudStore;
        private readonly IUidAuthAnalytics _analytics;
        private readonly IUidAuthCloudAnalytics _cloudAnalytics;
        private readonly bool _enableTokenStorageAuth;

        // PORTED_RVA: 0x535afe8
        static CompositeUidAuthStore()
        {
            _readOrder = new StoreKind[]
            {
                StoreKind.TokenStorage,
                StoreKind.FileSystem
            };
        }

        // PORTED_RVA: 0x53596e8
        // PORTED_RVA: 0x53596f0
        public string LastReadStoreLabel { get; private set; }

        // PORTED_RVA: 0x53596f8
        public CompositeUidAuthStore(string pathDir, IKeyStoreWrapper keyStoreWrapper, IUidAuthAnalytics analytics, bool enableTokenStorageAuth, bool enableCloudSaveAuth)
        {
            _fileSystemStore = new FileSystemUidAuthStore(pathDir);
            _enableTokenStorageAuth = enableTokenStorageAuth;
            if (enableTokenStorageAuth)
            {
                _analytics = analytics;
                _tokenStorageStore = new TokenStorageUidAuthStore(keyStoreWrapper, analytics);
            }
            else
            {
                _analytics = EmptyUidAuthAnalytics.Instance;
                _tokenStorageStore = EmptyUidAuthStore.Instance;
            }

            if (enableCloudSaveAuth)
            {
                _cloudAnalytics = analytics;
                _cloudStore = GpgsCloudUidAuthStoreFactory.Create(_cloudAnalytics);
            }
            else
            {
                _cloudAnalytics = EmptyUidAuthAnalytics.Instance;
                _cloudStore = EmptyUidAuthStore.Instance;
            }
        }

        // PORTED_RVA: 0x5359be8
        public CompositeUidAuthStore(IUidAuthStore tokenStorageStore, IUidAuthStore fileSystemStore, IUidAuthStore cloudStore, IUidAuthAnalytics analytics, bool enableTokenStorageAuth = true)
        {
            _tokenStorageStore = tokenStorageStore;
            _fileSystemStore = fileSystemStore;
            _cloudStore = cloudStore;
            _analytics = analytics;
            _cloudAnalytics = analytics;
            _enableTokenStorageAuth = enableTokenStorageAuth;
        }

        // PORTED_RVA: 0x5359c80
        public async IAwaiter<IValue> GetUidAuth()
        {
            StoreKind[] readOrder = _readOrder;
            for (int i = 0; i < readOrder.Length; i++)
            {
                StoreKind storeKind = readOrder[i];
                IValue value = await GetStore(storeKind).GetUidAuth();
                if (value != null && !value.IsNull)
                {
                    if (storeKind == StoreKind.FileSystem)
                    {
                        await BackfillTokenStorage(value);
                    }

                    SetReadStoreLabel(_analytics.StoreKindToAnalyticsLabel(storeKind));
                    SyncCloudUidAuth(value);
                    return value;
                }
            }

            SetReadStoreLabel(string.Empty);
            SyncCloudUidAuth(null);
            return null;
        }

        // PORTED_RVA: 0x5359d50
        private void SetReadStoreLabel(string label)
        {
            LastReadStoreLabel = label;
            CrashlyticsManager.SetKey("auth_uid_store", string.IsNullOrEmpty(label) ? "none" : label);
        }

        // PORTED_RVA: 0x5359e18
        public async IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            IAwaiter<IEither<IValue, IValue>> tokenStoreAwaiter = _tokenStorageStore.SaveUidAuth(data);
            IAwaiter<IEither<IValue, IValue>> fileSystemAwaiter = _fileSystemStore.SaveUidAuth(data);
            IEither<IValue, IValue> tokenStoreResult = await tokenStoreAwaiter;
            IEither<IValue, IValue> fileSystemResult = await fileSystemAwaiter;
            SaveCloudUidAuth(data);
            if (tokenStoreResult.IsRight && fileSystemResult.IsRight)
            {
                return ValueExtensions.Consts.EmptyRight;
            }

            StringValue message = new StringValue(FormatCompositeFailure("SaveUidAuth", tokenStoreResult, fileSystemResult));
            bool anySuccess = tokenStoreResult.IsRight || fileSystemResult.IsRight;
            _analytics.TrackSaveOutcome(GetSaveOutcome(tokenStoreResult, fileSystemResult));
            if (anySuccess)
            {
                return new Right<IValue, IValue>(message);
            }

            return new Left<IValue, IValue>(message);
        }

        // PORTED_RVA: 0x5359f04
        public async IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            IAwaiter<IEither<IValue, IValue>> tokenStoreAwaiter = _tokenStorageStore.DeleteUidAuth();
            IAwaiter<IEither<IValue, IValue>> fileSystemAwaiter = _fileSystemStore.DeleteUidAuth();
            IEither<IValue, IValue> tokenStoreResult = await tokenStoreAwaiter;
            IEither<IValue, IValue> fileSystemResult = await fileSystemAwaiter;
            DeleteCloudUidAuth();
            if (tokenStoreResult.IsRight && fileSystemResult.IsRight)
            {
                return ValueExtensions.Consts.EmptyRight;
            }

            _analytics.TrackDeleteOutcome(GetDeleteOutcome(tokenStoreResult, fileSystemResult));
            string message = FormatCompositeFailure("DeleteUidAuth", tokenStoreResult, fileSystemResult);
            return new Left<IValue, IValue>(new StringValue(message));
        }

        // PORTED_RVA: 0x5359fd0
        private async void SyncCloudUidAuth(IValue localAuth)
        {
            try
            {
                IValue cloudAuth = await _cloudStore.GetUidAuth();
                if (ShouldBackfillCloud(cloudAuth, localAuth))
                {
                    SaveCloudUidAuth(localAuth);
                }
            }
            catch (Exception ex)
            {
                _cloudAnalytics.TrackCloudGetOutcome("exception");
                CrashlyticsManager.LogException(new FirstCustomException(string.Format("[KeyStore] [CompositeUidAuthStore] ReadCloudUidAuth: cloud=exception('{0}')", ex), ex.StackTrace));
            }
        }

        // PORTED_RVA: 0x535a090
        private static bool ShouldBackfillCloud(IValue cloudAuth, IValue localAuth)
        {
            return localAuth != null && !localAuth.IsNull && cloudAuth != null && cloudAuth.IsNull;
        }

        // PORTED_RVA: 0x535a1a4
        private async void SaveCloudUidAuth(IValue data)
        {
            try
            {
                IEither<IValue, IValue> result = await _cloudStore.SaveUidAuth(data);
                LogCloudResult("SaveUidAuth", result);
            }
            catch (Exception ex)
            {
                _cloudAnalytics.TrackCloudSaveOutcome("exception");
                CrashlyticsManager.LogException(new FirstCustomException(string.Format("[KeyStore] [CompositeUidAuthStore] SaveUidAuth: cloud=exception('{0}')", ex), ex.StackTrace));
            }
        }

        // PORTED_RVA: 0x535a264
        private async void DeleteCloudUidAuth()
        {
            try
            {
                IEither<IValue, IValue> result = await _cloudStore.DeleteUidAuth();
                LogCloudResult("DeleteUidAuth", result);
            }
            catch (Exception ex)
            {
                _cloudAnalytics.TrackCloudDeleteOutcome("exception");
                CrashlyticsManager.LogException(new FirstCustomException(string.Format("[KeyStore] [CompositeUidAuthStore] DeleteUidAuth: cloud=exception('{0}')", ex), ex.StackTrace));
            }
        }

        // PORTED_RVA: 0x535a30c
        private async IAwaiter<IEither<IValue, IValue>> BackfillTokenStorage(IValue auth)
        {
            if (!_enableTokenStorageAuth)
            {
                return ValueExtensions.Consts.EmptyRight;
            }

            IEither<IValue, IValue> result = await _tokenStorageStore.SaveUidAuth(auth);
            _analytics.TrackSoftMigration(result.IsRight ? "success" : "fail");
            return result;
        }

        // PORTED_RVA: 0x535a3f4
        private IUidAuthStore GetStore(StoreKind storeKind)
        {
            if (storeKind == StoreKind.FileSystem)
            {
                return _fileSystemStore;
            }

            if (storeKind == StoreKind.TokenStorage)
            {
                return _tokenStorageStore;
            }

            return EmptyUidAuthStore.Instance;
        }

        // PORTED_RVA: 0x535a418
        private static string GetStoreName(StoreKind storeKind)
        {
            if (storeKind == StoreKind.TokenStorage)
            {
                return "tokenStorage";
            }

            if (storeKind == StoreKind.FileSystem)
            {
                return "fileSystem";
            }

            return "unknown";
        }

        // PORTED_RVA: 0x535a49c
        private static void LogCloudResult(string operation, IEither<IValue, IValue> cloudResult)
        {
            if (!cloudResult.IsRight)
            {
                return;
            }

            string text = cloudResult.AsRight?.AsString(string.Empty);
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
        }

        // PORTED_RVA: 0x535a640
        private static string GetSaveOutcome(IEither<IValue, IValue> tokenStoreResult, IEither<IValue, IValue> fileSystemResult)
        {
            if (IsTimeout(tokenStoreResult))
            {
                return "timeout";
            }

            if (fileSystemResult.IsRight)
            {
                return "partial_filesystem_only";
            }

            if (tokenStoreResult.IsRight)
            {
                return "partial_keystore_only";
            }

            return "full_fail";
        }

        // PORTED_RVA: 0x535a9a4
        private static string GetDeleteOutcome(IEither<IValue, IValue> tokenStoreResult, IEither<IValue, IValue> fileSystemResult)
        {
            if (IsTimeout(tokenStoreResult))
            {
                return "timeout";
            }

            if (fileSystemResult.IsRight)
            {
                return "partial_filesystem_only";
            }

            if (tokenStoreResult.IsRight)
            {
                return "partial_keystore_only";
            }

            return "full_fail";
        }

        // PORTED_RVA: 0x535a7e8
        private static bool IsTimeout(IEither<IValue, IValue> result)
        {
            return result.IsLeft && result.AsLeft.AsString(string.Empty) == "timeout";
        }

        // PORTED_RVA: 0x535ab4c
        private static string FormatCompositeFailure(string operation, IEither<IValue, IValue> tokenStoreResult, IEither<IValue, IValue> fileSystemResult)
        {
            string tokenStatus = tokenStoreResult.IsRight ? "ok" : "fail('" + tokenStoreResult.AsLeft.AsString(string.Empty) + "')";
            string fileSystemStatus = fileSystemResult.IsRight ? "ok" : "fail('" + fileSystemResult.AsLeft.AsString(string.Empty) + "')";
            return string.Concat(new string[]
            {
                operation,
                ": tokenStore=",
                tokenStatus,
                ", fileSystem=",
                fileSystemStatus
            });
        }
    }
}
