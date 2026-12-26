// PORTED_CLASS: LdoeClient.Utils.BroadcastMessageModel
namespace LdoeClient.Utils
{
    public class BroadcastMessageModel
    {
        // PORTED_RVA: 0x8921e18
        // PORTED_RVA: 0x8921eb4
        public event BroadcastMessageHandler MessageReceived;

        // PORTED_RVA: 0x8921f50
        public void SendMessage(BroadcastChannel channel, byte message)
        {
            MessageReceived?.Invoke(channel, message);
        }

        // PORTED_RVA: 0x8921f6c
        public BroadcastMessageModel()
        {
        }
    }
}
