// PORTED_CLASS: LdoeClient.Models.Chat.ServerModels.ChatMessagesModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Models.Model.ChatMessage;
using Models.Model.ChatMessages;

namespace LdoeClient.Models.Chat.ServerModels
{
    public class ChatMessagesModel : IChatMessagesModel, IChangeableChatMessagesModel
    {
        private readonly IChatMessages _chat;
        private readonly List<IChatMessage> _messages = new List<IChatMessage>();

        // PORTED_RVA: 0x89e0b18
        // PORTED_RVA: 0x89e0bc8
        public event Action<List<IChatMessage>> Added;

        // PORTED_RVA: 0x89e0c78
        public ChatMessagesModel(IChatMessages chat)
        {
            _chat = chat;
            _chat.Added += OnAdded;
        }

        // PORTED_RVA: 0x89e0de0
        public void Reset()
        {
            _messages.Clear();
            foreach (var message in _chat)
            {
                _messages.Add(message);
            }
            Update();
        }

        // PORTED_RVA: 0x89e1134
        public void Update()
        {
            CallAdded();
            _messages.Clear();
        }

        // PORTED_RVA: 0x89e121c
        private void OnAdded(ICollectionModel<IChatMessage> model, IChatMessage item)
        {
            _messages.Add(item);
        }

        // PORTED_RVA: 0x89e11ac
        private void CallAdded()
        {
            if (_messages.Count > 0)
            {
                Added?.Invoke(_messages);
            }
        }
    }
}
