// PORTED_CLASS: Client.Auth.Service.GhkAuthService
using System;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Manager;
using Client.Auth.Credentials;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;
using Framework.Http.Protocol;
using Framework.Http.Protocol.Ghk;

namespace Client.Auth.Service
{
    public sealed class GhkAuthService : IAuthService
    {
        private const string NotConfigured = "auth_service url is not configured";
        private readonly IGhkProtocol _protocol;
        private readonly SwitchModel<string> _urls;

        // PORTED_RVA: 0x5387698
        public GhkAuthService(IGhkProtocol protocol, SwitchModel<string> urls)
        {
            _protocol = protocol;
            _urls = urls;
        }

        // PORTED_RVA: 0x53876dc
        // PORTED_RVA: 0x53877e8
        // PORTED_RVA: 0x538812c
        public IAwaiter<IEither<ProtocolError<GuestError>, GuestResponse>> Guest(string deviceId)
        {
            return Send("Guest", url => _protocol.Guest(url, deviceId));
        }

        // PORTED_RVA: 0x53877f0
        // PORTED_RVA: 0x53878fc
        // PORTED_RVA: 0x53881e4
        public IAwaiter<IEither<ProtocolError<LoginError>, LoginResponse>> Login(string jwt)
        {
            return Send("Login", url => _protocol.Login(url, new Framework.Http.Dto.Request.Credentials(jwt)));
        }

        // PORTED_RVA: 0x5387904
        // PORTED_RVA: 0x5387a2c
        // PORTED_RVA: 0x53882d4
        public IAwaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> LoginLegacy(LegacyCredentials credentials, string deviceId)
        {
            return Send("Legacy", url => _protocol.Legacy(url, deviceId, credentials.Uid, credentials.Auth));
        }

        // PORTED_RVA: 0x5387a34
        // PORTED_RVA: 0x5387b40
        // PORTED_RVA: 0x53883ac
        public IAwaiter<IEither<ProtocolError<GameError>, GameResponse>> Game(string token)
        {
            return Send("Game", url => _protocol.Game(url, token));
        }

        // PORTED_RVA: 0x5387b48
        // PORTED_RVA: 0x5387c70
        // PORTED_RVA: 0x5388468
        public IAwaiter<IEither<ProtocolError<LinkError>, Unit>> Link(string token, string jwt)
        {
            return Send("Link", url => _protocol.Link(url, token, new Framework.Http.Dto.Request.Credentials(jwt)));
        }

        // PORTED_RVA: 0x5387c78
        // PORTED_RVA: 0x5387d84
        // PORTED_RVA: 0x538855c
        public IAwaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> GetLink(string token)
        {
            return Send("GetLink", url => _protocol.GetLink(url, token));
        }

        // PORTED_RVA: 0x5387d8c
        // PORTED_RVA: 0x5387e98
        // PORTED_RVA: 0x5387fb4
        public IAwaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string token)
        {
            return Send("ForwardToken", url => _protocol.ForwardToken(url, token));
        }

        // PORTED_RVA: 0x5387ea0
        // PORTED_RVA: 0x5387fac
        // PORTED_RVA: 0x5388070
        public IAwaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> OpsToken(string token)
        {
            return Send("OpsToken", url => _protocol.OpsToken(url, token));
        }

        // PORTED_RVA: 0x66d091c
        // PORTED_RVA: 0x83810d8
        // PORTED_RVA: 0x8381b3c
        private async IAwaiter<IEither<ProtocolError<TError>, TResponse>> Send<TError, TResponse>(string operation, Func<string, IAwaiter<IEither<ProtocolError<TError>, TResponse>>> request)
        {
            if (_urls.Count == 0)
                return new Left<ProtocolError<TError>, TResponse>(new ProtocolError<TError>.NoResponse(NotConfigured));

            int attempt = 1;
            while (true)
            {
                string url = _urls.Current;
                IEither<ProtocolError<TError>, TResponse> result = await Measure(operation, url, request);
                if (result.IsRight)
                    return result;
                if (!IsUnreachable(result.AsLeft))
                    return result;

                _urls.SwitchToNext();
                if (attempt >= _urls.Count)
                    return result;

                CrashlyticsManager.LogCustom(string.Concat(new string[]
                {
                    "[ghk] ",
                    operation,
                    " unreachable at ",
                    url,
                    ": ",
                    AuthReasons.Detail(result.AsLeft),
                    ", switching to ",
                    _urls.Current
                }));
                attempt++;
            }
        }

        // PORTED_RVA: 0x66d0698
        // PORTED_RVA: 0x8274828
        // PORTED_RVA: 0x827501c
        private static async IAwaiter<IEither<ProtocolError<TError>, TResponse>> Measure<TError, TResponse>(string operation, string url, Func<string, IAwaiter<IEither<ProtocolError<TError>, TResponse>>> request)
        {
            Stopwatch.StartNew();
            try
            {
                IEither<ProtocolError<TError>, TResponse> result = await request(url);
                _ = result.IsRight;
                return result;
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogCustom(string.Concat(new string[]
                {
                    "[ghk] ",
                    operation,
                    " response unreadable at ",
                    url,
                    ": ",
                    ex.GetType().Name,
                    ": ",
                    ex.Message
                }));
                return new Left<ProtocolError<TError>, TResponse>(new ProtocolError<TError>.InvalidFormat(0, ex.Message));
            }
        }

        // PORTED_RVA: 0x66d0558
        private static bool IsUnreachable<TError>(ProtocolError<TError> error)
        {
            if (error is ProtocolError<TError>.NoResponse)
                return true;
            if (error is ProtocolError<TError>.UnexpectedStatus unexpected && (unexpected.StatusCode == 403 || unexpected.StatusCode == 404))
                return true;
            return false;
        }
    }
}
