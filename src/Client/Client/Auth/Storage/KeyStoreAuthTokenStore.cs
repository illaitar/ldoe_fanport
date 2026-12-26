// PORTED_CLASS: Client.Auth.Storage.KeyStoreAuthTokenStore
using System;
using System.Diagnostics;
using System.Threading;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Client.LdoeKeyStore;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Core.Unit;
using Framework.Legacy.Core.Awaiter;

namespace Client.Auth.Storage
{
    public sealed class KeyStoreAuthTokenStore : IAuthTokenStore
    {
        public const string Key = "auth_token";
        private const string TimeoutReason = "timeout";
        private const string NativeFailReason = "native_fail";

        private readonly IKeyStoreWrapper _keyStore;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private readonly TimeSpan _timeout = TimeSpan.FromSeconds(5.0);

        // PORTED_RVA: 0x53528ec
        public KeyStoreAuthTokenStore(IKeyStoreWrapper keyStore)
        {
            _keyStore = keyStore;
        }

        // PORTED_RVA: 0x53529b0
        // PORTED_RVA: 0x5353b64
        public async IAwaiter<IEither<AuthTokenStoreFailure, string>> Get()
        {
            await _semaphore.WaitAsync();
            try
            {
                IEither<Unit, IEither<string, IMaybe<string>>> timed =
                    await _keyStore.Get(Key).WithTimeoutWhileResponsive(_timeout);
                if (timed.IsLeft)
                {
                    ReportFailure("read", TimeoutReason);
                    return new Left<AuthTokenStoreFailure, string>(new AuthTokenStoreFailure.Timeout());
                }

                IEither<string, IMaybe<string>> result = timed.AsRight;
                if (result.IsLeft)
                {
                    ReportFailure("read", NativeFailReason, result.AsLeft);
                    return new Left<AuthTokenStoreFailure, string>(new AuthTokenStoreFailure.Native(result.AsLeft));
                }

                IMaybe<string> maybe = result.AsRight;
                if (maybe.IsJust && !string.IsNullOrEmpty(maybe.AsJust))
                {
                    return new Right<AuthTokenStoreFailure, string>(maybe.AsJust);
                }

                return new Right<AuthTokenStoreFailure, string>(null);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5352a7c
        // PORTED_RVA: 0x5354f08
        public async IAwaiter<bool> Save(string token)
        {
            await _semaphore.WaitAsync();
            try
            {
                IEither<Unit, IEither<string, Unit>> timed =
                    await _keyStore.Put(Key, token).WithTimeoutWhileResponsive(_timeout);
                if (timed.IsLeft)
                {
                    ReportFailure("write", TimeoutReason);
                    return false;
                }

                IEither<string, Unit> result = timed.AsRight;
                if (result.IsLeft)
                {
                    ReportFailure("write", NativeFailReason, result.AsLeft);
                    return false;
                }

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5352b64
        // PORTED_RVA: 0x5352f80
        public async IAwaiter<bool> Delete()
        {
            await _semaphore.WaitAsync();
            try
            {
                IEither<Unit, IEither<string, Unit>> timed =
                    await _keyStore.Delete(Key).WithTimeoutWhileResponsive(_timeout);
                if (timed.IsLeft)
                {
                    ReportFailure("removal", TimeoutReason);
                    return false;
                }

                IEither<string, Unit> result = timed.AsRight;
                if (result.IsLeft)
                {
                    if (await IsStillStored())
                    {
                        ReportFailure("removal", NativeFailReason, result.AsLeft);
                    }
                    else
                    {
                        CrashlyticsManager.LogCustom("[store] Auth token removal reported a failure, but no token is stored detail=" + result.AsLeft);
                    }

                    return false;
                }

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x5352c30
        // PORTED_RVA: 0x5354750
        private async IAwaiter<bool> IsStillStored()
        {
            IEither<Unit, IEither<string, IMaybe<string>>> timed =
                await _keyStore.Get(Key).WithTimeout(_timeout);
            if (timed.IsLeft || timed.AsRight.IsLeft)
            {
                return true;
            }

            IMaybe<string> maybe = timed.AsRight.AsRight;
            return maybe.IsJust && !string.IsNullOrEmpty(maybe.AsJust);
        }

        // PORTED_RVA: 0x5352cf8
        private static void ReportFailure(string operation, string reason, string detail = null)
        {
            string log = detail == null
                ? "[store] Auth token " + operation + " failed reason=" + reason
                : "[store] Auth token " + operation + " failed reason=" + reason + " detail=" + detail;
            CrashlyticsManager.LogCustom(log);
            CrashlyticsManager.LogException(new FirstCustomException(
                "[Store] Auth token " + operation + " failed",
                new StackTrace().ToString()));
        }
    }
}
