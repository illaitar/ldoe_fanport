// PORTED_CLASS: LdoeClient.Senders.Craft.BattleCraftSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Craft
{
    public class BattleCraftSender : BaseCraftSender
    {
        // PORTED_RVA: 0x892ef94
        public BattleCraftSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892efc4
        protected override IMessage GetMessage(string recipe)
        {
            return new CraftMessage(recipe);
        }
    }
}
