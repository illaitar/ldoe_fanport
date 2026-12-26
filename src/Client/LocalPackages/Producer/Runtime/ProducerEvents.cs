// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerEvents
using System;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerEvents
    {
        private readonly ProducerEventSlot<Action<ProducerHandle, Producer>> _started = new ProducerEventSlot<Action<ProducerHandle, Producer>>();
        private readonly ProducerEventSlot<Action<ProducerOutcomeEvent>> _completed = new ProducerEventSlot<Action<ProducerOutcomeEvent>>();
        private readonly ProducerEventSlot<Action<ProducerOutcomeEvent>> _stopped = new ProducerEventSlot<Action<ProducerOutcomeEvent>>();
        private readonly ProducerEventSlot<Action<ProducerOutcomeEvent>> _failed = new ProducerEventSlot<Action<ProducerOutcomeEvent>>();

        // PORTED_RVA: 0x5d90e70
        public ProducerEvents()
        {
        }

        public event Action<ProducerHandle, Producer> Started
        {
            // PORTED_RVA: 0x5d907a0
            add => _started.Add(value);
            // PORTED_RVA: 0x5d907f8
            remove => _started.Remove(value);
        }

        public event Action<ProducerOutcomeEvent> Completed
        {
            // PORTED_RVA: 0x5d90850
            add => _completed.Add(value);
            // PORTED_RVA: 0x5d908a8
            remove => _completed.Remove(value);
        }

        public event Action<ProducerOutcomeEvent> Stopped
        {
            // PORTED_RVA: 0x5d90900
            add => _stopped.Add(value);
            // PORTED_RVA: 0x5d90958
            remove => _stopped.Remove(value);
        }

        public event Action<ProducerOutcomeEvent> Failed
        {
            // PORTED_RVA: 0x5d909b0
            add => _failed.Add(value);
            // PORTED_RVA: 0x5d90a08
            remove => _failed.Remove(value);
        }

        // PORTED_RVA: 0x5d90a60
        public void RaiseStarted(ProducerHandle handle, Producer producer)
        {
            Delegate[] handlers = _started.Snapshot();
            for (int i = 0; i < handlers.Length; i++)
            {
                try
                {
                    ((Action<ProducerHandle, Producer>)handlers[i])(handle, producer);
                }
                catch (Exception)
                {
                }
            }
        }

        // PORTED_RVA: 0x5d90c0c
        public void RaiseOutcome(ProducerOutcomeEvent evt)
        {
            switch (evt.Outcome)
            {
                case ProducerOutcome.Completed:
                    Raise(_completed, evt);
                    break;
                case ProducerOutcome.Stopped:
                    Raise(_stopped, evt);
                    break;
                case ProducerOutcome.Failed:
                    Raise(_failed, evt);
                    break;
            }
        }

        // PORTED_RVA: 0x5d90c7c
        private static void Raise(ProducerEventSlot<Action<ProducerOutcomeEvent>> slot, ProducerOutcomeEvent evt)
        {
            Delegate[] handlers = slot.Snapshot();
            for (int i = 0; i < handlers.Length; i++)
            {
                try
                {
                    ((Action<ProducerOutcomeEvent>)handlers[i])(evt);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
