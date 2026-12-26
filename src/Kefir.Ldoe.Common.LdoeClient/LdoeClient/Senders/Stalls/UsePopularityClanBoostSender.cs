// PORTED_CLASS: LdoeClient.Senders.Stalls.UsePopularityClanBoostSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class UsePopularityClanBoostSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89278ec
        public UsePopularityClanBoostSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892791c
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new UsePopularityClanBoostMessage(), callbacks);
        }
    }
}
