// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerEventSlot`1
using System;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerEventSlot<TDelegate> where TDelegate : Delegate
    {
        // PORTED_RVA: 0x7741908
        private static readonly Delegate[] Empty = Array.Empty<Delegate>();

        private TDelegate _handlers;
        private Delegate[] _snapshot;

        // PORTED_RVA: 0x7741900
        public ProducerEventSlot()
        {
        }

        // PORTED_RVA: 0x7741624
        public void Add(TDelegate handler)
        {
            if (handler == null)
            {
                return;
            }

            _handlers = (TDelegate)Delegate.Combine(_handlers, handler);
            _snapshot = null;
        }

        // PORTED_RVA: 0x7741734
        public void Remove(TDelegate handler)
        {
            if (handler == null)
            {
                return;
            }

            _handlers = (TDelegate)Delegate.Remove(_handlers, handler);
            _snapshot = null;
        }

        // PORTED_RVA: 0x7741844
        public Delegate[] Snapshot()
        {
            if (_handlers == null)
            {
                return Empty;
            }

            return _snapshot ?? (_snapshot = _handlers.GetInvocationList());
        }
    }
}
