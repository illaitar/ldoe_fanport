// PORTED_CLASS: LdoeClient.Models.Chat.ServerModels.PartyChatMessagesModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Models.Model.ChatMessage;
using Models.Model.ChatMessages;

namespace LdoeClient.Models.Chat.ServerModels
{
    public class PartyChatMessagesModel : IChangeableChatMessagesModel
    {
        private readonly IChatMessages _chat;
        private readonly List<IChatMessage> _messages = new List<IChatMessage>();

        // PORTED_RVA: 0x89e1a90
        // PORTED_RVA: 0x89e1b40
        public event Action<List<IChatMessage>> Added;

        // PORTED_RVA: 0x89e1bf0
        public PartyChatMessagesModel(IChatMessages chat)
        {
            _chat = chat;
            _chat.Added += OnAdded;
        }

        // PORTED_RVA: 0x89e1d58
        private void OnAdded(ICollectionModel<IChatMessage> model, IChatMessage item)
        {
            _messages.Add(item);
            Added?.Invoke(_messages);
            _messages.Clear();
        }
    }
}
