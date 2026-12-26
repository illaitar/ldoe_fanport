// PORTED_CLASS: Client.Auth.KefirId.KefirIdTokenClient
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Client.Auth.KefirId.Contract;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace Client.Auth.KefirId
{
    public sealed class KefirIdTokenClient : IKefirIdTokenClient, IKefirIdEndpointResolver
    {
        private const string IdTokenHeader = "X-Id-Token";
        private const string NotConfigured = "kefir_id url is not configured";
        private const int OkStatusCode = 200;
        private const int ServerErrorStatusCode = 500;
        private const int ReportedPayloadLimit = 200;
        private const int LogChunkLength = 700;

        private readonly IHttpTransport _transport;
        private readonly KefirIdApiSettings _settings;
        private readonly string _deviceId;
        private readonly LoginFlow _flow;

        // PORTED_RVA: 0x5393358
        public KefirIdTokenClient(IHttpTransport transport, KefirIdApiSettings settings, string deviceId)
        {
            _transport = transport;
            _settings = settings;
            _deviceId = deviceId;
            _flow = new LoginFlow(new IdTokenFlow(settings.OAuthClient));
        }

        // PORTED_RVA: 0x539349c
        public IAwaiter<IEither<SignInFailure, string>> LoginAppleSdk(AppleSdkCredentials body, string nickname)
        {
            return Exchange("apple-sdk", body, nickname, KefirIdLoginContext.Default.AppleSdkCredentials);
        }

        // PORTED_RVA: 0x539366c
        public IAwaiter<IEither<SignInFailure, string>> LoginAppleGameCenter(GameCenterCredentials body, string nickname)
        {
            return Exchange("apple-game-center", body, nickname, KefirIdLoginContext.Default.GameCenterCredentials);
        }

        // PORTED_RVA: 0x539383c
        public IAwaiter<IEither<SignInFailure, string>> LoginAppleGameCenterLegacy(GameCenterLegacyCredentials body, string nickname)
        {
            return Exchange("apple-game-center-legacy", body, nickname, KefirIdLoginContext.Default.GameCenterLegacyCredentials);
        }

        // PORTED_RVA: 0x5393a0c
        public IAwaiter<IEither<SignInFailure, string>> LoginGoogleSdk(GoogleSdkCredentials body, string nickname)
        {
            return Exchange("google-sdk", body, nickname, KefirIdLoginContext.Default.GoogleSdkCredentials);
        }

        // PORTED_RVA: 0x5393bdc
        public IAwaiter<IEither<SignInFailure, string>> LoginGooglePlay(GooglePlayCredentials body, string nickname)
        {
            return Exchange("google-play", body, nickname, KefirIdLoginContext.Default.GooglePlayCredentials);
        }

        // PORTED_RVA: 0x5393dac
        public IAwaiter<IEither<SignInFailure, string>> LoginHuaweiSdk(HuaweiSdkCredentials body, string nickname)
        {
            return Exchange("huawei-sdk", body, nickname, KefirIdLoginContext.Default.HuaweiSdkCredentials);
        }

        // PORTED_RVA: 0x5393f7c
        public IAwaiter<IEither<SignInFailure, string>> LoginHuaweiSdkMigration(HuaweiSdkMigrationCredentials body, string nickname)
        {
            return Exchange("huawei-sdk-migration", body, nickname, KefirIdLoginContext.Default.HuaweiSdkMigrationCredentials);
        }

        // PORTED_RVA: 0x539414c
        // PORTED_RVA: 0x5394d90
        // PORTED_RVA: 0x5394df8
        // PORTED_RVA: 0x5394e00
        // PORTED_RVA: 0x5394e78
        // PORTED_RVA: 0x5395430
        public async IAwaiter<KefirIdEndpoint> Resolve()
        {
            if (_settings.Endpoints.Count == 0)
                return null;

            await Send("probe", endpoint => new Uri(endpoint.JwksUrl), HttpMethod.Get, Array.Empty<(string, string)>(), null);
            return _settings.Endpoints.Current;
        }

        // PORTED_RVA: 0x6718e5c
        // PORTED_RVA: 0x69b7af4
        // PORTED_RVA: 0x69b7afc
        // PORTED_RVA: 0x753ce2c
        // PORTED_RVA: 0x753d9b8
        private async IAwaiter<IEither<SignInFailure, string>> Exchange<TBody>(
            string handle,
            TBody body,
            string nickname,
            JsonTypeInfo<TBody> bodyTypeInfo)
            where TBody : KefirIdCredentials
        {
            if (_settings.Endpoints.Count == 0)
                return new Left<SignInFailure, string>(new SignInFailure.NetworkError(NotConfigured));

            body.Flow = _flow;
            body.Nickname = KefirIdNickname.Clamp(nickname);
            byte[] content = JsonSerializer.SerializeToUtf8Bytes(body, bodyTypeInfo);

            var result = await Send(handle, endpoint => new Uri(endpoint.LoginUrl(handle)), HttpMethod.Post, CreateHeaders(), content);
            if (result.IsLeft)
                return new Left<SignInFailure, string>(new SignInFailure.NetworkError(result.AsLeft));

            HttpResponse response = result.AsRight;
            if (response.StatusCode != OkStatusCode)
            {
                string payload = ReadPayload(response.Data);
                SignInFailure failure = Failure(response.StatusCode, payload);
                if (failure is SignInFailure.Rejected)
                    ReportUnexpected(handle, string.Format("http_{0} payload={1}", response.StatusCode, ClipPayload(payload)));
                return new Left<SignInFailure, string>(failure);
            }

            if (!response.Headers.TryGetValues(IdTokenHeader, out IEnumerable<string> values))
            {
                ReportUnexpected(handle, "X-Id-Token header is missing");
                return new Left<SignInFailure, string>(new SignInFailure.Rejected(response.StatusCode, "X-Id-Token header is missing"));
            }

            string idToken = values.FirstOrDefault();
            if (string.IsNullOrEmpty(idToken))
            {
                ReportUnexpected(handle, "X-Id-Token header is empty");
                return new Left<SignInFailure, string>(new SignInFailure.Rejected(response.StatusCode, "X-Id-Token header is empty"));
            }

            return new Right<SignInFailure, string>(idToken);
        }

        // PORTED_RVA: 0x5394214
        // PORTED_RVA: 0x5395488
        // PORTED_RVA: 0x5396124
        private async IAwaiter<IEither<string, HttpResponse>> Send(
            string operation,
            Func<KefirIdEndpoint, Uri> uri,
            HttpMethod method,
            (string, string)[] headers,
            byte[] content)
        {
            SwitchModel<KefirIdEndpoint> endpoints = _settings.Endpoints;
            for (int attempt = 1; ; attempt++)
            {
                KefirIdEndpoint current = endpoints.Current;
                IEither<string, HttpResponse> response = content != null
                    ? await _transport.Send(method, uri(current), headers, content)
                    : await _transport.Send(method, uri(current), headers);

                if (response.IsRight && !IsUnreachableStatus(response.AsRight.StatusCode))
                    return response;

                endpoints.SwitchToNext();
                if (attempt >= endpoints.Count)
                    return response;

                string reason = response.IsLeft
                    ? response.AsLeft
                    : string.Format("http_{0}", response.AsRight.StatusCode);
                CrashlyticsManager.LogCustom(string.Concat(new string[]
                {
                    "[kefirid] ",
                    operation,
                    " unreachable at ",
                    current.Api,
                    ": ",
                    reason,
                    ", switching to ",
                    endpoints.Current.Api,
                }));
            }
        }

        // PORTED_RVA: 0x5394360
        private static void ReportUnexpected(string handle, string detail)
        {
            CrashlyticsManager.LogCustom("[kefirid] Login " + handle + " rejected: " + detail);
            CrashlyticsManager.LogException(
                new FirstCustomException("[KefirIdTokenClient] Kefir ID " + handle + " login rejected", new StackTrace().ToString()));
        }

        // PORTED_RVA: 0x53944e4
        private static bool IsUnreachableStatus(int statusCode)
        {
            return statusCode == 403 || statusCode == 404;
        }

        // PORTED_RVA: 0x53944f4
        private static SignInFailure Failure(int statusCode, string payload)
        {
            if (statusCode >= ServerErrorStatusCode)
                return new SignInFailure.NetworkError(string.Format("http_{0} {1}", statusCode, payload), statusCode);
            return new SignInFailure.Rejected(statusCode, payload);
        }

        // PORTED_RVA: 0x5394704
        private static string ReadPayload(byte[] data)
        {
            if (data == null || data.Length <= 0)
                return string.Empty;
            return Encoding.UTF8.GetString(data);
        }

        // PORTED_RVA: 0x5394760
        private static string ClipPayload(string payload)
        {
            if (payload.Length <= ReportedPayloadLimit)
                return payload;
            return payload.Substring(0, ReportedPayloadLimit) + "…";
        }

        // PORTED_RVA: 0x53947dc
        private static void LogRequest(string operation, string description)
        {
            int chunks = (description.Length + (LogChunkLength - 1)) / LogChunkLength;
            for (int i = 0; i < chunks; i++)
            {
                int offset = i * LogChunkLength;
                description.Substring(offset, Math.Min(LogChunkLength, description.Length - offset));
            }
        }

        // PORTED_RVA: 0x53948ac
        private static string DescribeRequest(HttpMethod method, Uri uri, (string, string)[] headers, byte[] content)
        {
            var sb = new StringBuilder();
            sb.Append(method.Method).Append(' ').Append(uri).Append(", headers: ");
            for (int i = 0; i < headers.Length; i++)
            {
                var (name, value) = headers[i];
                sb.Append(name).Append('=').Append(value).Append("; ");
            }
            if (content != null)
            {
                sb.Append("body: ").Append(ReadPayload(content));
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x5394a60
        private (string, string)[] CreateHeaders()
        {
            var headers = new List<(string, string)>
            {
                ("Content-Type", "application/json"),
                ("X-OAuth-Client", _settings.OAuthClient),
                ("X-Device-ID", _deviceId),
            };
            if (_settings.ForceRegister)
            {
                headers.Add(("x-force-register", "true"));
            }
            return headers.ToArray();
        }
    }
}
