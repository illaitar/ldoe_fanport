// PORTED_CLASS: LdoeClient.Senders.ItemsCollection.MoveToItemsCollectionMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.ItemsCollection
{
    public class MoveToItemsCollectionMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8929d24
        public MoveToItemsCollectionMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8929d54
        public void Send(string slot, string entityId, string collection)
        {
            _wrapper.SendMessage(new MoveToItemsCollectionMessage(slot, entityId, collection), new NoCallbacks());
        }
    }
}
