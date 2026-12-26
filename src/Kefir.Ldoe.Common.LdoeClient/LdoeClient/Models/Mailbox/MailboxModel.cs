// PORTED_CLASS: LdoeClient.Models.Mailbox.MailboxModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Mailbox.Letters;

namespace LdoeClient.Models.Mailbox
{
    public class MailboxModel : IPutMailboxModel, IMailboxModel
    {
        private readonly List<IMailboxLetterModel> _messages;
        private IMailboxLetterModel _lastSelectedMessage;

        // PORTED_RVA: 0x8984ed8
        // PORTED_RVA: 0x8984f88
        public event Action<IMailboxLetterModel> MessageAdded;

        // PORTED_RVA: 0x8985038
        // PORTED_RVA: 0x89850e8
        public event Action<IMailboxLetterModel> MessageSelected;

        // PORTED_RVA: 0x8985198
        // PORTED_RVA: 0x8985248
        public event Action<IMailboxLetterModel> MessageRemoved;

        // PORTED_RVA: 0x89852f8
        // PORTED_RVA: 0x89853a8
        public event Action<IMailboxLetterModel> MessageChecked;

        // PORTED_RVA: 0x89859f0
        public IMailboxLetterModel CurrentSelected => _lastSelectedMessage;

        // PORTED_RVA: 0x89859f8
        public IReadOnlyList<IMailboxLetterModel> Messages => _messages;

        // PORTED_RVA: 0x8985a00
        public bool HasNewMessages => _messages.Exists(x => !x.IsChecked);

        // PORTED_RVA: 0x8985458
        public MailboxModel()
        {
            _messages = new List<IMailboxLetterModel>();
        }

        // PORTED_RVA: 0x89854e0
        void IPutMailboxModel.PutMessage(IMailboxLetterModel message)
        {
            _messages.Add(message);
            AddMessageListeners(message);
            MessageAdded?.Invoke(message);
        }

        // PORTED_RVA: 0x8985744
        private void OnMessageDeleted(IMailboxLetterModel message)
        {
            _messages.Remove(message);
            RemoveMessageListeners(message);
            MessageRemoved?.Invoke(message);
            if (_lastSelectedMessage == message)
            {
                _lastSelectedMessage = null;
                MessageSelected?.Invoke(_lastSelectedMessage);
            }
        }

        // PORTED_RVA: 0x8985998
        private void OnMessageCheckedChanged(IMailboxLetterModel mailboxLetterModel)
        {
            MessageChecked?.Invoke(mailboxLetterModel);
        }

        // PORTED_RVA: 0x89855bc
        private void AddMessageListeners(IMailboxLetterModel message)
        {
            message.Deleted += OnMessageDeleted;
            message.MarkedChecked += OnMessageCheckedChanged;
        }

        // PORTED_RVA: 0x898580c
        private void RemoveMessageListeners(IMailboxLetterModel message)
        {
            message.Deleted -= OnMessageDeleted;
            message.MarkedChecked -= OnMessageCheckedChanged;
        }

        // PORTED_RVA: 0x89859b4
        public void SelectMessage(IMailboxLetterModel message)
        {
            _lastSelectedMessage = message;
            MessageSelected?.Invoke(_lastSelectedMessage);
        }

        // PORTED_RVA: 0x8985b04
        public void Dispose()
        {
            foreach (var message in _messages)
            {
                RemoveMessageListeners(message);
            }

            _messages.Clear();
        }
    }
}
