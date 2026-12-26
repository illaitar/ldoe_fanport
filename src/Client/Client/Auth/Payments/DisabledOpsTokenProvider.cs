// PORTED_CLASS: Client.Auth.Payments.DisabledOpsTokenProvider
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Auth.Payments
{
    public sealed class DisabledOpsTokenProvider : IOpsTokenProvider
    {
        private readonly string _reason;

        // PORTED_RVA: 0x538d5b4
        public DisabledOpsTokenProvider(string reason)
        {
            _reason = reason;
        }

        // PORTED_RVA: 0x538d5e4
        public IAwaiter<IEither<OpsTokenFailure, string>> GetToken()
        {
            var awaiter = new Awaiter<IEither<OpsTokenFailure, string>>();
            awaiter.Complete(new Left<OpsTokenFailure, string>(new OpsTokenFailure("ops_disabled")));
            return awaiter;
        }
    }
}
