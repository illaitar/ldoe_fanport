// PORTED_CLASS: Client.Auth.Payments.GhkOpsTokenProvider
using Client.Auth.Service;
using Client.Auth.Session;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Auth.Payments
{
    public sealed class GhkOpsTokenProvider : IOpsTokenProvider
    {
        private readonly IAuthService _authService;
        private readonly IGameSession _session;

        // PORTED_RVA: 0x538d734
        public GhkOpsTokenProvider(IAuthService authService, IGameSession session)
        {
            _authService = authService;
            _session = session;
        }

        // PORTED_RVA: 0x538d778
        // PORTED_RVA: 0x538d8f0
        // PORTED_RVA: 0x538df44
        public async IAwaiter<IEither<OpsTokenFailure, string>> GetToken()
        {
            string authToken = _session.AuthToken;
            if (string.IsNullOrEmpty(authToken))
                return Fail("sign_in_required");

            var response = await _authService.OpsToken(authToken);
            if (response.IsLeft)
                return Fail(GhkFailures.Of(response.AsLeft).Reason);

            return new Right<OpsTokenFailure, string>(response.AsRight.Token);
        }

        // PORTED_RVA: 0x538d840
        private static IEither<OpsTokenFailure, string> Fail(string reason)
        {
            return new Left<OpsTokenFailure, string>(new OpsTokenFailure(reason));
        }
    }
}
