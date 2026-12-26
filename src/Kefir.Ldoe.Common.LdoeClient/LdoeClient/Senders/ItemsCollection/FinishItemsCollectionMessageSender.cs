// PORTED_CLASS: LdoeClient.Senders.ItemsCollection.FinishItemsCollectionMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.ItemsCollection
{
    public class FinishItemsCollectionMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8929bfc
        public FinishItemsCollectionMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8929c2c
        public void Send(string entityId, string collection, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new FinishItemsCollectionMessage(entityId, collection), callbacks);
        }
    }
}
