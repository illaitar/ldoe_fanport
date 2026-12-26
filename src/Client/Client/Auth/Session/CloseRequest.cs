// PORTED_CLASS: Client.Auth.Session.CloseRequest
using Framework.Async.Awaiter;

namespace Client.Auth.Session
{
    internal sealed class CloseRequest
    {
        private const float CloseTimeoutSeconds = 5f;
        public readonly string Reason;
        private readonly Awaiter<string> _completion = new Awaiter<string>();
        private float _timeout;

        // PORTED_RVA: 0x536e128
        public IAwaiter<string> Awaiter => _completion;

        // PORTED_RVA: 0x536e08c
        public CloseRequest(string reason)
        {
            Reason = reason;
        }

        // PORTED_RVA: 0x536e130
        public void BeginClosing(float now)
        {
            _timeout = now + CloseTimeoutSeconds;
        }

        // PORTED_RVA: 0x536e140
        public bool IsExpired(float now)
        {
            return _timeout <= now;
        }

        // PORTED_RVA: 0x536e150
        public void Complete(string reason)
        {
            _completion.Complete(reason);
        }
    }
}
