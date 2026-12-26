// PORTED_CLASS: Client.Auth.Session.OpenRequest
namespace Client.Auth.Session
{
    internal sealed class OpenRequest
    {
        private readonly int _maxReconnects;

        // PORTED_RVA: 0x53735cc
        // PORTED_RVA: 0x53735d4
        public bool IsPending { get; private set; } = true;

        // PORTED_RVA: 0x53735dc
        // PORTED_RVA: 0x53735e4
        public int Reconnects { get; private set; }

        // PORTED_RVA: 0x537361c
        public bool CanReconnect => Reconnects < _maxReconnects;

        // PORTED_RVA: 0x53735ec
        public OpenRequest(int maxReconnects)
        {
            _maxReconnects = maxReconnects;
        }

        // PORTED_RVA: 0x537362c
        public void BeginAttempt()
        {
            IsPending = false;
        }

        // PORTED_RVA: 0x5373634
        public void BeginReconnect()
        {
            IsPending = false;
            Reconnects++;
        }
    }
}
