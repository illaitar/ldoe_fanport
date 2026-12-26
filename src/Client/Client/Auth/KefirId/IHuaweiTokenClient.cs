// PORTED_CLASS: Client.Auth.KefirId.IHuaweiTokenClient
namespace Client.Auth.KefirId
{
    public interface IHuaweiTokenClient
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<global::Client.Auth.KefirId.SignInFailure, string>> LoginHuaweiSdk(global::Client.Auth.KefirId.Huawei.HuaweiCredential huaweiCredential);
    }
}
