// PORTED_CLASS: Client.Auth.KefirId.IKefirIdTokenClient
namespace Client.Auth.KefirId
{
    public interface IKefirIdTokenClient : global::Client.Auth.KefirId.IKefirIdEndpointResolver
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginAppleSdk(global::Client.Auth.KefirId.Contract.AppleSdkCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginAppleGameCenter(global::Client.Auth.KefirId.Contract.GameCenterCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginAppleGameCenterLegacy(global::Client.Auth.KefirId.Contract.GameCenterLegacyCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginGoogleSdk(global::Client.Auth.KefirId.Contract.GoogleSdkCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginGooglePlay(global::Client.Auth.KefirId.Contract.GooglePlayCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginHuaweiSdk(global::Client.Auth.KefirId.Contract.HuaweiSdkCredentials body, string nickname);
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginHuaweiSdkMigration(global::Client.Auth.KefirId.Contract.HuaweiSdkMigrationCredentials body, string nickname);
    }
}
