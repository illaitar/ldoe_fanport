// PORTED_CLASS: LdoeClient.Controllers.SyncUnreliableUdpInputSender.ISyncUnreliableUdpInputSender
using LdoeClient.Controllers.SyncUnreliableUdpInputGenerator;
using LdoeClient.Models.Fields;

namespace LdoeClient.Controllers.SyncUnreliableUdpInputSender
{
    public interface ISyncUnreliableUdpInputSender
    {
        event SyncUnreliableUdpInputSenderHandler OnNewInput;
        void Set(ISyncUnreliableUdpInputGenerator inputGenerator);
        void SetInputIndex(ILongField inputIndex);
        void Unset();
        void Update();
        void Reset();
        void Stop();
        void Start();
    }
}
