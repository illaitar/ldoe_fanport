// PORTED_CLASS: LdoeClient.Models.Mailbox.Letters.BaseMailboxLetterModel
using System;

namespace LdoeClient.Models.Mailbox.Letters
{
    public abstract class BaseMailboxLetterModel : IMailboxLetterModel
    {
        private bool _checked;

        // PORTED_RVA: 0x8985d84
        // PORTED_RVA: 0x8985e34
        public event Action<IMailboxLetterModel> Deleted;

        // PORTED_RVA: 0x8985ee4
        // PORTED_RVA: 0x8985f94
        public event Action<IMailboxLetterModel> MarkedChecked;

        // PORTED_RVA: 0x89860e0
        public bool IsChecked => _checked;

        public abstract long ReceiveTs { get; }
        public abstract string Id { get; }
        public abstract string Type { get; }

        // PORTED_RVA: 0x8986044
        protected BaseMailboxLetterModel(bool isChecked)
        {
            _checked = isChecked;
        }

        // PORTED_RVA: 0x898606c
        public void MarkChecked()
        {
            if (!_checked)
            {
                _checked = true;
                OnChecked();
                MarkedChecked?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x89860bc
        public void Delete()
        {
            Deleted?.Invoke(this);
        }

        // PORTED_RVA: 0x89860dc
        protected virtual void OnChecked()
        {
        }

        public abstract string GetArgument(string key);
    }
}
