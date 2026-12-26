// PORTED_CLASS: Client.Auth.KefirId.Huawei.IHuaweiSignInSdk
namespace Client.Auth.KefirId.Huawei
{
    public interface IHuaweiSignInSdk
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.Huawei.HuaweiSignInFailure, global::Client.Auth.KefirId.Huawei.HuaweiCredential>> SignIn();
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.Huawei.HuaweiSignInFailure, global::Client.Auth.KefirId.Huawei.HuaweiCredential>> SilentSignIn();
    }
}
