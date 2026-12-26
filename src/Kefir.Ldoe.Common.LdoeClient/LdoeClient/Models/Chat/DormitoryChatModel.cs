// PORTED_CLASS: LdoeClient.Models.Chat.DormitoryChatModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;

namespace LdoeClient.Models.Chat
{
    public class DormitoryChatModel : SendChatModel
    {
        private readonly Dictionary<string, IMemberMessageValue> _messagesById;
        private long _endCooldownTs;
        private long _lastAddedId;

        // PORTED_RVA: 0x89df7d8
        public override bool IsCooldown => _now.Get < _endCooldownTs;

        // PORTED_RVA: 0x89d81bc
        public DormitoryChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend)
            : base(group, id, maxMessageCount, now, isCanSend)
        {
            _messagesById = new Dictionary<string, IMemberMessageValue>();
        }

        // PORTED_RVA: 0x89df3a4
        public override void Add(IMessageValue message, bool withActionUpdate = true)
        {
            if (message is IMemberMessageValue memberMessage)
            {
                if (!_messagesById.ContainsKey(memberMessage.MessageId))
                {
                    long id = Convert.ToInt64(memberMessage.MessageId);
                    if (id > _lastAddedId)
                    {
                        _messagesById.Add(memberMessage.MessageId, memberMessage);
                        base.Add(message, withActionUpdate);
                        _lastAddedId = id;
                    }
                }
            }
            else
            {
                base.Add(message, withActionUpdate);
            }
        }

        // PORTED_RVA: 0x89df61c
        protected override void Remove(IMessageValue message)
        {
            if (message is IMemberMessageValue memberMessage && _messagesById.ContainsKey(memberMessage.MessageId))
            {
                _messagesById.Remove(memberMessage.MessageId);
            }
            base.Remove(message);
        }

        // PORTED_RVA: 0x89df88c
        public void SetEndCooldownTs(long ts)
        {
            _endCooldownTs = ts;
        }
    }
}
