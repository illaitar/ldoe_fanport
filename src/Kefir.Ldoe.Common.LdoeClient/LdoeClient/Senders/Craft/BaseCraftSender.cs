// PORTED_CLASS: LdoeClient.Senders.Craft.BaseCraftSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Craft
{
    public abstract class BaseCraftSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892ee08
        protected BaseCraftSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892ee38
        public void Send(string recipe, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("BaseCraftSender::Send - recipe: {0}", recipe);
            _wrapper.SendMessage(GetMessage(recipe), callbacks);
        }

        protected abstract IMessage GetMessage(string recipe);
    }
}
