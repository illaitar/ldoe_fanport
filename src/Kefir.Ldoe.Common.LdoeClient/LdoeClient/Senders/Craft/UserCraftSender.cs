// PORTED_CLASS: LdoeClient.Senders.Craft.UserCraftSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Craft
{
    public class UserCraftSender : BaseCraftSender
    {
        // PORTED_RVA: 0x892f020
        public UserCraftSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892f050
        protected override IMessage GetMessage(string recipe)
        {
            return new UserCraftMessage(recipe);
        }
    }
}
