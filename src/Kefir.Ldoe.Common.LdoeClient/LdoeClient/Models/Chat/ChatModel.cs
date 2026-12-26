// PORTED_CLASS: LdoeClient.Models.Chat.ChatModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat
{
    public class ChatModel : IChatModel
    {
        protected readonly INow _now;
        private readonly bool _isCanSend;
        private readonly string _group;
        private readonly string _id;
        private readonly int _maxMessageCount;
        private List<IMessageValue> _messages;
        private int _newMessageCount;

        // PORTED_RVA: 0x89d393c
        public event Action<IMessageValue> Added;

        // PORTED_RVA: 0x89d3a9c
        public event Action<IMessageValue> Updated;

        // PORTED_RVA: 0x89d3bfc
        public event Action<IMessageValue> Removed;

        // PORTED_RVA: 0x89d3d5c
        public event Action NewMessagesCountUpdated;

        // PORTED_RVA: 0x89d4608
        public int NewMessageCount
        {
            get => _newMessageCount;
            // PORTED_RVA: 0x89d425c
            private set
            {
                _newMessageCount = value;
                NewMessagesCountUpdated?.Invoke();
            }
        }

        // PORTED_RVA: 0x89d46d8
        public IEnumerable<IMessageValue> Messages => _messages;

        // PORTED_RVA: 0x89d4d64
        public bool IsCanSend => _isCanSend;

        // PORTED_RVA: 0x89d4d6c
        public virtual bool IsCooldown => false;

        // PORTED_RVA: 0x89d4d74
        public string Group => _group;

        // PORTED_RVA: 0x89d4d7c
        public string Id => _id;

        // PORTED_RVA: 0x89d3e94
        public ChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend)
        {
            _messages = new List<IMessageValue>();
            _group = group;
            _id = id;
            _now = now;
            _maxMessageCount = maxMessageCount;
            _isCanSend = isCanSend;
        }

        // PORTED_RVA: 0x89d3f80
        public virtual void Add(IMessageValue message, bool withActionUpdate = true)
        {
            _messages.Add(message);
            if (message.Type != "error" && message.Type != "warning"
                && message is ITaggedMessageValue taggedMessage
                && taggedMessage.TagValue.Owner != TagValue.OwnerType.Player)
            {
                NewMessageCount++;
            }
            if (withActionUpdate)
            {
                Added?.Invoke(message);
            }
            Updated?.Invoke(message);
        }

        // PORTED_RVA: 0x89d427c
        protected virtual void Remove(IMessageValue message)
        {
            Removed?.Invoke(message);
        }

        // PORTED_RVA: 0x89d4298
        public void CheckForOverflow()
        {
            int overflow = _messages.Count - _maxMessageCount;
            if (overflow <= 0)
            {
                overflow = 0;
            }
            foreach (IMessageValue message in _messages.Take(overflow))
            {
                Remove(message);
            }
            _messages = _messages.Skip(overflow).ToList();
        }

        // PORTED_RVA: 0x89d4600
        public virtual bool CheckSendMessage(string message)
        {
            return false;
        }

        // PORTED_RVA: 0x89d4610
        public void CallMessagesUpdate()
        {
            NewMessagesCountUpdated?.Invoke();
        }

        // PORTED_RVA: 0x89d462c
        public virtual void Clear()
        {
            _messages.Clear();
            NewMessageCount = 0;
        }

        // PORTED_RVA: 0x89d46b8
        public void MarkReaded()
        {
            NewMessageCount = 0;
        }

        // PORTED_RVA: 0x89d46e0
        public void FilterMessage(IBlackListModel blackList)
        {
            List<string> filterTypes = new List<string>
            {
                "local",
                "clan",
                "private"
            };
            List<IMessageValue> filtered = new List<IMessageValue>();
            foreach (IMessageValue message in _messages)
            {
                if (filterTypes.Contains(message.Type))
                {
                    ITaggedMessageValue tagged = (ITaggedMessageValue)message;
                    if (!blackList.Contains(tagged.TagValue.Name, tagged.TagValue.Index))
                    {
                        filtered.Add(message);
                    }
                }
                else
                {
                    filtered.Add(message);
                }
            }
            _messages = filtered;
        }
    }
}
