// PORTED_CLASS: Framework.Http.Protocol.Ghk.GhkProtocol
using System;
using System.Net.Http;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Context;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;
using Framework.Http.Extensions;
using Framework.Http.HttpTransport;

namespace Framework.Http.Protocol.Ghk
{
    public class GhkProtocol : IGhkProtocol
    {
        private readonly IHttpTransport _transport;

        // PORTED_RVA: 0x88b15b4
        public GhkProtocol(IHttpTransport transport)
        {
            _transport = transport;
        }

        // PORTED_RVA: 0x88b15e4
        public IAwaiter<IEither<ProtocolError<GuestError>, GuestResponse>> Guest(string url, string deviceId)
        {
            return _transport
                .Send(HttpMethod.Post, url, "guest", new (string, string)[] { ("device_id", deviceId) })
                .Await(GuestContext.Default.GuestResponse, GuestContext.Default.GuestError, 422);
        }

        // PORTED_RVA: 0x88b1b1c
        public IAwaiter<IEither<ProtocolError<LoginError>, LoginResponse>> Login(string url, Credentials credentials)
        {
            return _transport
                .Send(HttpMethod.Post, url, "login", Array.Empty<(string, string)>(), credentials, LoginContext.Default.Credentials)
                .Await(LoginContext.Default.LoginResponse, LoginContext.Default.LoginError, 422);
        }

        // PORTED_RVA: 0x88b1de4
        public IAwaiter<IEither<ProtocolError<GameError>, GameResponse>> Game(string url, string authToken)
        {
            return _transport
                .Send(HttpMethod.Post, url, "game", new (string, string)[] { ("auth_token", authToken) })
                .Await(GameContext.Default.GameResponse, GameContext.Default.GameError, 422);
        }

        // PORTED_RVA: 0x88b2220
        public IAwaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> GetLink(string url, string authToken)
        {
            return _transport
                .Send(HttpMethod.Get, url, "link", new (string, string)[] { ("auth_token", authToken) })
                .Await(GetLinkContext.Default.LinkResponse, GetLinkContext.Default.GetLinkError, 422);
        }

        // PORTED_RVA: 0x88b265c
        public IAwaiter<IEither<ProtocolError<LinkError>, Unit>> Link(string url, string authToken, Credentials credentials)
        {
            return _transport
                .Send(HttpMethod.Post, url, "link", new (string, string)[] { ("auth_token", authToken) }, credentials, LinkContext.Default.Credentials)
                .AwaitUnit(LinkContext.Default.LinkError, 422);
        }

        // PORTED_RVA: 0x88b2900
        public IAwaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string url, string authToken)
        {
            return _transport
                .Send(HttpMethod.Get, url, "forward_token", new (string, string)[] { ("auth_token", authToken) })
                .Await(ForwardTokenContext.Default.ForwardTokenResponse, ForwardTokenContext.Default.ForwardTokenError, 422);
        }

        // PORTED_RVA: 0x88b2d3c
        public IAwaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> OpsToken(string url, string authToken)
        {
            return _transport
                .Send(HttpMethod.Get, url, "ops_token", new (string, string)[] { ("auth_token", authToken) })
                .Await(OpsTokenContext.Default.OpsTokenResponse, OpsTokenContext.Default.OpsTokenError, 422);
        }

        // PORTED_RVA: 0x88b2fb0
        public IAwaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> Legacy(string url, string deviceId, string uid, string token)
        {
            return _transport
                .Send(HttpMethod.Post, url, "legacy", new (string, string)[] { ("device_id", deviceId), ("token", token), ("uid", uid) })
                .Await(LegacyContext.Default.LegacyResponse, LegacyContext.Default.LegacyError, 422);
        }
    }
}
