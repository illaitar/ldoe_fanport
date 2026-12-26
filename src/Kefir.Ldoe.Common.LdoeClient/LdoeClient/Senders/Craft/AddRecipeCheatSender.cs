// PORTED_CLASS: LdoeClient.Senders.Craft.AddRecipeCheatSender
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders.Craft
{
    public class AddRecipeCheatSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892edd8
        public AddRecipeCheatSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }
    }
}
