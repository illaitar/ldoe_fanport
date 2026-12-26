// PORTED_CLASS: Client.Auth.Session.PlayerBlobLoader
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.Requests;
using Extensions;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Auth.Session
{
    public class PlayerBlobLoader
    {
        public const string Cancelled = "cancelled";

        // PORTED_RVA: 0x5373bc0
        internal static readonly HashSet<string> RetriableErrors = new HashSet<string>
        {
            "load_lock",
            "save_lock",
            "migration_lock"
        };

        private readonly RequestManager _requestManager;
        private SimpleCancellationToken _cancellation;

        // PORTED_RVA: 0x5373648
        public PlayerBlobLoader(RequestManager requestManager)
        {
            _requestManager = requestManager;
        }

        // PORTED_RVA: 0x5373678
        // PORTED_RVA: 0x5373ce0
        public async IAwaiter<IEither<string, IDictionary<string, object>>> Load()
        {
            _cancellation?.Cancel();
            SimpleCancellationToken cancellation = new SimpleCancellationToken();
            _cancellation = cancellation;
            IEither<string, IDictionary<string, object>> result = await Run(cancellation);
            if (cancellation.IsCancelled)
            {
                return CancelledResult();
            }

            return result;
        }

        // PORTED_RVA: 0x5373744
        public void Cancel()
        {
            _cancellation?.Cancel();
        }

        // PORTED_RVA: 0x5373758
        // PORTED_RVA: 0x5374180
        private async IAwaiter<IEither<string, IDictionary<string, object>>> Run(SimpleCancellationToken cancellation)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "crc", _requestManager.SpecInfo.ToString() }
            };
            IEither<string, IDictionary<string, object>> lastResult =
                new Left<string, IDictionary<string, object>>("no_attempts");

            for (int i = 0; i < 5; i++)
            {
                if (cancellation.IsCancelled)
                {
                    return CancelledResult();
                }

                IEither<global::Models.Unit.Unit, Request> response =
                    await _requestManager.SendSocketRequest("load", parameters).WithCancellationToken(cancellation);
                if (response.IsLeft)
                {
                    return CancelledResult();
                }

                string error = response.AsRight.GetError();
                if (string.IsNullOrEmpty(error))
                {
                    IEither<string, IDictionary<string, object>> parsed = ParseResponse(response.AsRight.GetResponse());
                    if (!parsed.IsLeft)
                    {
                        return parsed;
                    }

                    lastResult = parsed;
                    CrashlyticsManager.LogCustom(string.Format("[blob] Load attempt {0} parse failed: {1}", i, parsed.AsLeft));
                    continue;
                }

                lastResult = new Left<string, IDictionary<string, object>>(error);
                CrashlyticsManager.LogCustom(string.Format("[blob] Load attempt {0} failed: {1}", i, error));
                if (error == "account_deleted")
                {
                    return lastResult;
                }

                if (RetriableErrors.Contains(error))
                {
                    await Task.Delay(1000).ContinueInMainThread();
                }
            }

            if (!cancellation.IsCancelled)
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[BlobLoader] Player blob load failed after 5 attempts: " + lastResult.AsLeft,
                    new StackTrace().ToString()));
            }

            return lastResult;
        }

        // PORTED_RVA: 0x5373840
        internal static IEither<string, IDictionary<string, object>> ParseResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
            {
                return new Left<string, IDictionary<string, object>>("response is empty");
            }

            try
            {
                IDictionary<string, object> dict = (IDictionary<string, object>)JSON.Parse(response);
                string error = dict.GetString("error", "");
                if (error == "invalid_checksum")
                {
                    CrashlyticsManager.LogCustom("[blob] Server blob is empty: invalid_checksum");
                }

                if (string.IsNullOrEmpty(error) || error == "invalid_checksum")
                {
                    return new Right<string, IDictionary<string, object>>(dict);
                }

                return new Left<string, IDictionary<string, object>>(error);
            }
            catch (Exception ex)
            {
                return new Left<string, IDictionary<string, object>>(ex.Message);
            }
        }

        // PORTED_RVA: 0x5373b38
        private static IEither<string, IDictionary<string, object>> CancelledResult()
        {
            return new Left<string, IDictionary<string, object>>(Cancelled);
        }
    }
}
