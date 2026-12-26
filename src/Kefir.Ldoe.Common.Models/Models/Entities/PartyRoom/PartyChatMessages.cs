// PORTED_CLASS: Models.Entities.PartyRoom.PartyChatMessages
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.ChatMessage;
using Models.Model.ChatMessages;
using Models.Model.HybridStorageModel;

namespace Models.Entities.PartyRoom
{
    public class PartyChatMessages : HybridStorageModel, IChatMessages, ICollectionModel<IChatMessage>, IEnumerable<IChatMessage>, IEnumerable, IDictionaryCollection<IChatMessage>, IModel, IProperty, IIdentified
    {
        // PORTED_RVA: 0x8c4336c
        public event KeyModelsHandler<IChatMessage> Added;

#pragma warning disable 0067
        // PORTED_RVA: 0x8c434cc
        public event KeyModelsHandler<IChatMessage> Removed;
#pragma warning restore 0067

        // PORTED_RVA: 0x8c4362c
        public new int Count => _data.Count;

        // PORTED_RVA: 0x8c438cc
        public IEnumerable<string> Keys => _data.Keys;

        // PORTED_RVA: 0x8c438e4
        public IChatMessage this[string key] => GetProperty<IChatMessage>(key).Item2;

        // PORTED_RVA: 0x8c43644
        public PartyChatMessages(string id, IEntity entity)
            : base(id, entity, (messageId, _) => BuildMessageFactory(messageId, entity))
        {
            _data.PropertyAdded += InternalOnPropertyAdded;
        }

        // PORTED_RVA: 0x8c43798
        private static IProperty BuildMessageFactory(string messageId, IEntity entity)
        {
            return new PartyChatMessage(messageId, entity);
        }

        // PORTED_RVA: 0x8c43800
        public IEnumerator<IChatMessage> GetEnumerator()
        {
            return GetProperties<PartyChatMessage>().GetEnumerator();
        }

        // PORTED_RVA: 0x8c438c0
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8c438c4
        public bool Contains(string key)
        {
            return ContainsProperty(key);
        }

        // PORTED_RVA: 0x8c43944
        public bool TryGetValue(string key, out IChatMessage value)
        {
            return TryGetProperty(key, out value);
        }

        // PORTED_RVA: 0x8c439a4
        public void ClearMessages()
        {
            Clear();
        }

        // PORTED_RVA: 0x8c439ac
        private void InternalOnPropertyAdded(IProperty property)
        {
            if (property is IChatMessage message)
            {
                Added?.Invoke(this, message);
            }
        }
    }
}
