// PORTED_CLASS: LdoeClient.Models.Chat.QuickRatingChatModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;

namespace LdoeClient.Models.Chat
{
    public class QuickRatingChatModel : SendChatModel
    {
        private readonly Dictionary<string, IMemberMessageValue> _messagesById = new Dictionary<string, IMemberMessageValue>();
        private long _endCooldownTs;
        private long _lastAddedId;

        // PORTED_RVA: 0x89e0a5c
        public override bool IsCooldown => _now.Get < _endCooldownTs;

        // PORTED_RVA: 0x89d8278
        public QuickRatingChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend)
            : base(group, id, maxMessageCount, now, isCanSend)
        {
        }

        // PORTED_RVA: 0x89e0628
        public override void Add(IMessageValue message, bool withActionUpdate = true)
        {
            if (message is IMemberMessageValue)
            {
                var memberMessage = (IMemberMessageValue)message;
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
                return;
            }
            base.Add(message, withActionUpdate);
        }

        // PORTED_RVA: 0x89e08a0
        protected override void Remove(IMessageValue message)
        {
            if (message is IMemberMessageValue)
            {
                var memberMessage = (IMemberMessageValue)message;
                if (_messagesById.ContainsKey(memberMessage.MessageId))
                {
                    _messagesById.Remove(memberMessage.MessageId);
                }
            }
            base.Remove(message);
        }

        // PORTED_RVA: 0x89e0b10
        public void SetEndCooldownTs(long ts)
        {
            _endCooldownTs = ts;
        }
    }
}
