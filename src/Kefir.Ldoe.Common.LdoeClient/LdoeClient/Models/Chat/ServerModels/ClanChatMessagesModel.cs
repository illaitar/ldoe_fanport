// PORTED_CLASS: LdoeClient.Models.Chat.ServerModels.ClanChatMessagesModel
using System;
using System.Collections.Generic;
using Models.Model.ChatMessage;
using Models.Model.ClanChat;
using Models.Model.DictionaryModel;

namespace LdoeClient.Models.Chat.ServerModels
{
    public class ClanChatMessagesModel : IChatMessagesModel, IChangeableChatMessagesModel
    {
        private readonly IClanChat _chat;
        private readonly List<IChatMessage> _messages = new List<IChatMessage>();

        // PORTED_RVA: 0x89e12c8
        // PORTED_RVA: 0x89e1378
        public event Action<List<IChatMessage>> Added;

        // PORTED_RVA: 0x89d208c
        public ClanChatMessagesModel(IClanChat chat)
        {
            _chat = chat;
            _chat.Added += OnAdded;
        }

        // PORTED_RVA: 0x89e1428
        public void Reset()
        {
            _messages.Clear();
            foreach (var key in _chat.Keys)
            {
                _messages.Add(_chat[key]);
            }
            Update();
        }

        // PORTED_RVA: 0x89e1878
        public void Update()
        {
            CallAdded();
            _messages.Clear();
        }

        // PORTED_RVA: 0x89e1960
        private void OnAdded(IDictionaryModel<IChatMessage> model, string key)
        {
            _messages.Add(model[key]);
        }

        // PORTED_RVA: 0x89e18f0
        private void CallAdded()
        {
            if (_messages.Count > 0)
            {
                Added?.Invoke(_messages);
            }
        }
    }
}
