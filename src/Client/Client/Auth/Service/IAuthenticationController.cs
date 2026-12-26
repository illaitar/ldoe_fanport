// PORTED_CLASS: Client.Auth.Service.IAuthenticationController
namespace Client.Auth.Service
{
    public interface IAuthenticationController
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.TokenFailure, global::Client.Auth.Service.TokenAcquired>> GetToken(global::Client.Auth.Session.SessionIntent intent);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.RoomFailure, global::Framework.Http.Dto.Response.GameResponse>> OpenRoom(string token);
        global::Framework.Async.Awaiter.IAwaiter<bool> InvalidateToken();
        void Update(float now);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.LinkFailure, global::Framework.Core.Unit.Unit>> Link(string token, string jwt);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.AuthFailure, string>> GetLinkedKefirId(string token);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.Service.AuthFailure, string>> GetForwardToken(string token);
    }
}
