// PORTED_CLASS: Client.Auth.Service.MockAuthService
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthContract;
using Client.Auth.Credentials;
using Client.Auth.Session;
using Client.Auth.Storage.UidAuth;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Response;
using Framework.Http.Protocol;
using Framework.Legacy.Core.Value;
using LdoeClient.Network;

namespace Client.Auth.Service
{
    public sealed class MockAuthService : IAuthService
    {
        private readonly IHttpHost _httpHost;
        private readonly IUidAuthStore _uidAuthStore;
        private string _uid;
        private IValue _auth;
        private string _linkedKefirId;

        // PORTED_RVA: 0x5388908
        public MockAuthService(IHttpHost httpHost, IUidAuthStore uidAuthStore)
        {
            _httpHost = httpHost;
            _uidAuthStore = uidAuthStore;
        }

        // PORTED_RVA: 0x538894c
        // PORTED_RVA: 0x538b154
        // PORTED_RVA: 0x538b700
        public async IAwaiter<IEither<ProtocolError<GuestError>, GuestResponse>> Guest(string deviceId)
        {
            IEither<string, string> registered = await RegisterNewAccount();
            if (registered.IsLeft)
                return new Left<ProtocolError<GuestError>, GuestResponse>(new ProtocolError<GuestError>.NoResponse(registered.AsLeft));
            return new Right<ProtocolError<GuestError>, GuestResponse>(new GuestResponse(registered.AsRight, true));
        }

        // PORTED_RVA: 0x5388a14
        // PORTED_RVA: 0x538b758
        // PORTED_RVA: 0x538bd04
        public async IAwaiter<IEither<ProtocolError<LoginError>, LoginResponse>> Login(string jwt)
        {
            IEither<string, string> registered = await RegisterNewAccount();
            if (registered.IsLeft)
                return new Left<ProtocolError<LoginError>, LoginResponse>(new ProtocolError<LoginError>.NoResponse(registered.AsLeft));
            return new Right<ProtocolError<LoginError>, LoginResponse>(new LoginResponse(registered.AsRight, true));
        }

        // PORTED_RVA: 0x5388adc
        // PORTED_RVA: 0x538bd5c
        // PORTED_RVA: 0x538c788
        private async IAwaiter<IEither<string, string>> RegisterNewAccount()
        {
            IEither<string, (string uid, IValue auth)> generated = await Generate();
            if (generated.IsLeft)
                return new Left<string, string>(generated.AsLeft);

            _uid = generated.AsRight.uid;
            _auth = generated.AsRight.auth;
            List<IValue> list = new List<IValue>();
            list.Add(new StringValue(_uid));
            list.Add(_auth);
            await _uidAuthStore.SaveUidAuth(new ListValue(list));
            string token = EncodeToken(_uid, SocketAuthCodec.Encode(_auth));
            return new Right<string, string>(token);
        }

        // PORTED_RVA: 0x5388ba4
        public IAwaiter<IEither<ProtocolError<LinkError>, Unit>> Link(string token, string jwt)
        {
            _linkedKefirId = "mock-kefir-id";
            Awaiter<IEither<ProtocolError<LinkError>, Unit>> awaiter = new Awaiter<IEither<ProtocolError<LinkError>, Unit>>();
            awaiter.Complete(new Right<ProtocolError<LinkError>, Unit>(Unit.unit));
            return awaiter;
        }

        // PORTED_RVA: 0x5388cc0
        public IAwaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> GetLink(string token)
        {
            IEither<ProtocolError<GetLinkError>, LinkResponse> result = string.IsNullOrEmpty(_linkedKefirId)
                ? (IEither<ProtocolError<GetLinkError>, LinkResponse>)new Left<ProtocolError<GetLinkError>, LinkResponse>(new ProtocolError<GetLinkError>.Rejected(new GetLinkError.Database(GetLinkError.DatabaseMessage.UserNotFound)))
                : new Right<ProtocolError<GetLinkError>, LinkResponse>(new LinkResponse(_linkedKefirId));

            Awaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>> awaiter = new Awaiter<IEither<ProtocolError<GetLinkError>, LinkResponse>>();
            awaiter.Complete(result);
            return awaiter;
        }

        // PORTED_RVA: 0x5388e98
        public IAwaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> ForwardToken(string token)
        {
            Awaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>> awaiter = new Awaiter<IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse>>();
            awaiter.Complete(new Right<ProtocolError<ForwardTokenError>, ForwardTokenResponse>(new ForwardTokenResponse("mock-fwd-token")));
            return awaiter;
        }

        // PORTED_RVA: 0x5388fbc
        public IAwaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> OpsToken(string token)
        {
            Awaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>> awaiter = new Awaiter<IEither<ProtocolError<OpsTokenError>, OpsTokenResponse>>();
            awaiter.Complete(new Left<ProtocolError<OpsTokenError>, OpsTokenResponse>(new ProtocolError<OpsTokenError>.Rejected(new OpsTokenError.Token(OpsTokenError.TokenMessage.GenerationDisabled))));
            return awaiter;
        }

        // PORTED_RVA: 0x5389114
        public IAwaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> LoginLegacy(LegacyCredentials credentials, string deviceId)
        {
            _uid = credentials.Uid;
            _auth = SocketAuthCodec.Decode(credentials.Auth);
            Awaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>> awaiter = new Awaiter<IEither<ProtocolError<LegacyError>, LegacyResponse>>();
            awaiter.Complete(new Right<ProtocolError<LegacyError>, LegacyResponse>(new LegacyResponse(EncodeToken(credentials.Uid, credentials.Auth))));
            return awaiter;
        }

        // PORTED_RVA: 0x53892d8
        // PORTED_RVA: 0x538a034
        // PORTED_RVA: 0x538aa9c
        public async IAwaiter<IEither<ProtocolError<GameError>, GameResponse>> Game(string token)
        {
            if (string.IsNullOrEmpty(_uid))
                await RestoreIdentity(token);

            if (string.IsNullOrEmpty(_uid) || _auth == null || _auth.IsNull)
                return new Left<ProtocolError<GameError>, GameResponse>(new ProtocolError<GameError>.Rejected(new GameError.Database(GameError.DatabaseMessage.UserNotFound)));

            string uid = _uid;
            IEither<string, (string host, int port, string token)> channel = await ChannelHttp(uid, _auth);
            if (channel.IsLeft)
                return new Left<ProtocolError<GameError>, GameResponse>(new ProtocolError<GameError>.NoResponse(channel.AsLeft));

            return new Right<ProtocolError<GameError>, GameResponse>(new GameResponse(uid, channel.AsRight.token, channel.AsRight.host, (ushort)channel.AsRight.port));
        }

        // PORTED_RVA: 0x53893c0
        // PORTED_RVA: 0x538c7e0
        // PORTED_RVA: 0x538ce20
        private async IAwaiter<Unit> RestoreIdentity(string token)
        {
            if (MockToken.TryDecode(token, out LegacyPair pair))
            {
                _uid = pair.Uid;
                _auth = SocketAuthCodec.Decode(pair.Auth);
                return Unit.unit;
            }

            IValue stored = await _uidAuthStore.GetUidAuth();
            if (stored != null && !stored.IsNull)
            {
                _uid = stored[0].AsString();
                _auth = stored[1];
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x5389268
        private static string EncodeToken(string uid, string authBase64)
        {
            return MockToken.Encode(new LegacyPair(uid, authBase64));
        }

        // PORTED_RVA: 0x53894a8
        // PORTED_RVA: 0x5389674
        // PORTED_RVA: 0x538967c
        // PORTED_RVA: 0x5389764
        // PORTED_RVA: 0x538aaf4
        // PORTED_RVA: 0x538b0fc
        private async IAwaiter<IEither<string, (string uid, IValue auth)>> Generate()
        {
            TaskCompletionSource<IEither<string, (string uid, IValue auth)>> tcs = new TaskCompletionSource<IEither<string, (string uid, IValue auth)>>();
            void OnRegisterCompleted(string uid, IValue auth)
            {
                tcs.TrySetResult(new Right<string, (string uid, IValue auth)>((uid, auth)));
            }
            void OnClosed(string reason)
            {
                tcs.TrySetResult(new Left<string, (string uid, IValue auth)>(reason));
            }

            _httpHost.RegisterCompleted += OnRegisterCompleted;
            _httpHost.Closed += OnClosed;
            try
            {
                _httpHost.Generate();
                return await tcs.Task;
            }
            finally
            {
                _httpHost.RegisterCompleted -= OnRegisterCompleted;
                _httpHost.Closed -= OnClosed;
            }
        }

        // PORTED_RVA: 0x5389574
        // PORTED_RVA: 0x5389808
        // PORTED_RVA: 0x5389810
        // PORTED_RVA: 0x538991c
        // PORTED_RVA: 0x53899c0
        // PORTED_RVA: 0x5389fdc
        private async IAwaiter<IEither<string, (string host, int port, string token)>> ChannelHttp(string uid, IValue auth)
        {
            TaskCompletionSource<IEither<string, (string host, int port, string token)>> tcs = new TaskCompletionSource<IEither<string, (string host, int port, string token)>>();
            void OnChannelCompleted(string host, int port, string token)
            {
                tcs.TrySetResult(new Right<string, (string host, int port, string token)>((host, port, token)));
            }
            void OnClosed(string reason)
            {
                tcs.TrySetResult(new Left<string, (string host, int port, string token)>(reason));
            }

            _httpHost.ChannelCompleted += OnChannelCompleted;
            _httpHost.Closed += OnClosed;
            try
            {
                _httpHost.Channel(uid, auth);
                return await tcs.Task;
            }
            finally
            {
                _httpHost.ChannelCompleted -= OnChannelCompleted;
                _httpHost.Closed -= OnClosed;
            }
        }
    }
}
