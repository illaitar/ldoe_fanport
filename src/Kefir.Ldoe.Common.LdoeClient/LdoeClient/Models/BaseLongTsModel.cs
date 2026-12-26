// PORTED_CLASS: LdoeClient.Models.BaseLongTsModel
using System;

namespace LdoeClient.Models
{
    public abstract class BaseLongTsModel : ILongTsModel
    {
        // PORTED_RVA: 0x8943094
        // PORTED_RVA: 0x8943130
        public event Action Elapsed;

        // PORTED_RVA: 0x89431cc
        // PORTED_RVA: 0x894327c
        public event Action<long, long> ValueChanged;

        public abstract long Value { get; }

        public abstract bool IsElapsed { get; }

        // PORTED_RVA: 0x894332c
        protected void CallElapsed()
        {
            Elapsed?.Invoke();
        }

        // PORTED_RVA: 0x8943348
        protected void CallValueChanged(long oldValue, long newValue)
        {
            ValueChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x8943364
        public virtual void AddListeners()
        {
        }

        // PORTED_RVA: 0x8943368
        public virtual void RemoveListeners()
        {
        }

        public abstract void ExternalCallElapsed();

        // PORTED_RVA: 0x894336c
        protected BaseLongTsModel()
        {
        }
    }
}
