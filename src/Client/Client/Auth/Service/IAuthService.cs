// PORTED_CLASS: Client.Auth.Service.IAuthService
namespace Client.Auth.Service
{
    public interface IAuthService
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.GuestError>, global::Framework.Http.Dto.Response.GuestResponse>> Guest(string deviceId);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.LoginError>, global::Framework.Http.Dto.Response.LoginResponse>> Login(string jwt);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.LegacyError>, global::Framework.Http.Dto.Response.LegacyResponse>> LoginLegacy(global::Client.Auth.Credentials.LegacyCredentials credentials, string deviceId);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.GameError>, global::Framework.Http.Dto.Response.GameResponse>> Game(string token);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.LinkError>, global::Framework.Core.Unit.Unit>> Link(string token, string jwt);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.GetLinkError>, global::Framework.Http.Dto.Response.LinkResponse>> GetLink(string token);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.ForwardTokenError>, global::Framework.Http.Dto.Response.ForwardTokenResponse>> ForwardToken(string token);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Framework.Http.Protocol.ProtocolError<global::Framework.Http.Dto.Error.OpsTokenError>, global::Framework.Http.Dto.Response.OpsTokenResponse>> OpsToken(string token);
    }
}
