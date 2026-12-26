// PORTED_CLASS: Client.Auth.Storage.UidAuth.TokenStorageUidAuthStore
using System;
using System.Diagnostics;
using System.Threading;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Client.LdoeKeyStore;
using Framework.Core.Maybe;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using Models.Extensions;
using CoreEither = Framework.Core.Either;
using CoreUnit = Framework.Core.Unit.Unit;

namespace Client.Auth.Storage.UidAuth
{
    public class TokenStorageUidAuthStore : IUidAuthStore
    {
        private readonly IKeyStoreWrapper _keyStore;
        private readonly IUidAuthAnalytics _analytics;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private const string _authKey = "uid_auth";
        private readonly TimeSpan _timeout = TimeSpan.FromSeconds(5.0);

        // PORTED_RVA: 0x5359a4c
        public TokenStorageUidAuthStore(IKeyStoreWrapper keyStore, IUidAuthAnalytics analytics)
        {
            _keyStore = keyStore;
            _analytics = analytics;
        }

        // PORTED_RVA: 0x5364d64
        public async IAwaiter<IValue> GetUidAuth()
        {
            await _semaphore.WaitAsync();
            try
            {
                CoreEither.IEither<CoreUnit, CoreEither.IEither<string, IMaybe<string>>> either = await _keyStore.Get(_authKey).WithTimeoutWhileResponsive(_timeout);
                if (either.IsLeft)
                {
                    string.Format("[KeyStore] [TokenStorageUidAuthStore] Get timed out: {0}", either.AsLeft);
                    _analytics.TrackGetAnomaly("timeout");
                    return null;
                }

                CoreEither.IEither<string, IMaybe<string>> result = either.AsRight;
                if (result.IsLeft)
                {
                    return null;
                }

                IMaybe<string> maybe = result.AsRight;
                if (!maybe.IsJust || string.IsNullOrEmpty(maybe.AsJust))
                {
                    return null;
                }

                try
                {
                    byte[] bytes = Convert.FromBase64String(maybe.AsJust);
                    if (new EtfDecoder().TryDecode(bytes, out IValue value))
                    {
                        return value;
                    }

                    await CleanupAfterFailedOperation("get_decode_fail");
                    CrashlyticsManager.LogException(new FirstCustomException("[KeyStore] [TokenStorageUidAuthStore] Get decode failed, delete auth pair", new StackTrace().ToString()));
                    _analytics.TrackGetAnomaly("decode_fail");
                    return null;
                }
                catch (Exception ex)
                {
                    await CleanupAfterFailedOperation("get_decode_fail");
                    CrashlyticsManager.LogException(new FirstCustomException("[KeyStore] [TokenStorageUidAuthStore] Corrupted base64: " + ex.Message, ex.StackTrace));
                    _analytics.TrackGetAnomaly("decode_fail");
                    return null;
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5364e30
        public async IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            await _semaphore.WaitAsync();
            try
            {
                byte[] encoded = new EtfEncoder().Encode(data);
                string base64 = Convert.ToBase64String(encoded);
                CoreEither.IEither<CoreUnit, CoreEither.IEither<string, CoreUnit>> either = await _keyStore.Put(_authKey, base64).WithTimeoutWhileResponsive(_timeout);
                if (either.IsLeft)
                {
                    await CleanupAfterFailedOperation("timeout");
                    return ValueExtensions.Consts.Timeout;
                }

                CoreEither.IEither<string, CoreUnit> result = either.AsRight;
                if (result.IsLeft)
                {
                    await CleanupAfterFailedOperation(result.AsLeft);
                    return new Left<IValue, IValue>(new StringValue(result.AsLeft));
                }

                return ValueExtensions.Consts.EmptyRight;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5364f1c
        public async IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            await _semaphore.WaitAsync();
            try
            {
                CoreEither.IEither<CoreUnit, CoreEither.IEither<string, CoreUnit>> either = await _keyStore.Delete(_authKey).WithTimeoutWhileResponsive(_timeout);
                if (either.IsLeft)
                {
                    return ValueExtensions.Consts.Timeout;
                }

                CoreEither.IEither<string, CoreUnit> result = either.AsRight;
                if (result.IsLeft)
                {
                    return new Left<IValue, IValue>(new StringValue(result.AsLeft));
                }

                return ValueExtensions.Consts.EmptyRight;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5364fe8
        private async IAwaiter<CoreEither.IEither<string, CoreUnit>> CleanupAfterFailedOperation(string reason)
        {
            CrashlyticsManager.LogCustom("[store] Dropping keystore auth pair after " + reason);
            CoreEither.IEither<CoreUnit, CoreEither.IEither<string, CoreUnit>> either = await _keyStore.Delete(_authKey).WithTimeoutWhileResponsive(_timeout);
            if (either.IsLeft)
            {
                return new CoreEither.Left<string, CoreUnit>("timeout");
            }

            CoreEither.IEither<string, CoreUnit> result = either.AsRight;
            if (result.IsLeft)
            {
                CrashlyticsManager.LogCustom("[store] Keystore auth pair drop failed: " + result.AsLeft);
            }

            return result;
        }
    }
}
