// PORTED_CLASS: Client.Auth.Storage.UidAuth.IUidAuthStore
namespace Client.Auth.Storage.UidAuth
{
    public interface IUidAuthStore
    {
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Value.IValue> GetUidAuth();
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> SaveUidAuth(global::Framework.Legacy.Core.Value.IValue data);
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> DeleteUidAuth();
    }
}
