// PORTED_CLASS: Client.Auth.Payments.IOpsTokenProvider
namespace Client.Auth.Payments
{
    public interface IOpsTokenProvider
    {
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Client.Auth.Payments.OpsTokenFailure, string>> GetToken();
    }
}
