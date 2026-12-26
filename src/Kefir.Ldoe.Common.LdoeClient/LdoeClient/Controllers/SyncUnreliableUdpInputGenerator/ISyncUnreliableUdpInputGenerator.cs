// PORTED_CLASS: LdoeClient.Controllers.SyncUnreliableUdpInputGenerator.ISyncUnreliableUdpInputGenerator
namespace LdoeClient.Controllers.SyncUnreliableUdpInputGenerator
{
    public interface ISyncUnreliableUdpInputGenerator
    {
        event SyncUnreliableUdpInputGeneratorHandler Generated;
        void Generate();
    }
}
