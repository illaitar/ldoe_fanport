// PORTED_CLASS: Client.Auth.Session.SessionPhase
namespace Client.Auth.Session
{
    public enum SessionPhase
    {
        Disconnected = 0,
        Disconnecting = 1,
        AcquiringToken = 2,
        OpeningRoom = 3,
        InvalidatingToken = 4,
        Connecting = 5,
        Connected = 6,
    }
}
