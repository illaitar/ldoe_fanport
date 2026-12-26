// PORTED_CLASS: LdoeClient.Senders.Inbox.UseGachaItemSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message;

namespace LdoeClient.Senders.Inbox
{
    public class UseGachaItemSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892d2ec
        public UseGachaItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892d31c
        public void Send(string gachaId, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("UseGachaItemSender::Send - gacha: {0}", gachaId);
            _wrapper.SendMessage(new UseGachaMessage(gachaId), callbacks);
        }

        // PORTED_RVA: 0x892d494
        public void Send(string gachaId, int count, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("UseGachaItemSender::Send - gacha: {0}", gachaId);
            _wrapper.SendMessage(new UseMultipleGachaMessage(gachaId, count), callbacks);
        }
    }
}
