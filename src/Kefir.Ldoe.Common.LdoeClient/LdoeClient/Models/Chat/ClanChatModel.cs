// PORTED_CLASS: LdoeClient.Models.Chat.ClanChatModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;

namespace LdoeClient.Models.Chat
{
    public class ClanChatModel : SendChatModel
    {
        private readonly Dictionary<string, IMemberMessageValue> _messagesById;
        private long _endCooldownTs;
        private long _lastAddedId;

        // PORTED_RVA: 0x89dee5c
        public override bool IsCooldown => _now.Get < _endCooldownTs;

        // PORTED_RVA: 0x89d8100
        public ClanChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend)
            : base(group, id, maxMessageCount, now, isCanSend)
        {
            _messagesById = new Dictionary<string, IMemberMessageValue>();
        }

        // PORTED_RVA: 0x89def10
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

        // PORTED_RVA: 0x89df188
        protected override void Remove(IMessageValue message)
        {
            if (message is IMemberMessageValue memberMessage && _messagesById.ContainsKey(memberMessage.MessageId))
            {
                _messagesById.Remove(memberMessage.MessageId);
            }
            base.Remove(message);
        }

        // PORTED_RVA: 0x89df344
        public override void Clear()
        {
            _messagesById.Clear();
            base.Clear();
        }

        // PORTED_RVA: 0x89df39c
        public void SetEndCooldownTs(long ts)
        {
            _endCooldownTs = ts;
        }
    }
}
