// PORTED_CLASS: Client.Auth.Service.RoomFailure
namespace Client.Auth.Service
{
    public sealed class RoomFailure
    {
        // PORTED_RVA: 0x538ce78
        public string Reason { get; }

        // PORTED_RVA: 0x538ce80
        public bool TokenRejected { get; }

        // PORTED_RVA: 0x5387228
        public RoomFailure(string reason, bool tokenRejected = false)
        {
            Reason = reason;
            TokenRejected = tokenRejected;
        }
    }
}
