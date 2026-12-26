// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerRun
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerRun
    {
        private Action<ProducerRun, ProducerOutcome> _outcome;
        private Action<Producer> _ended;

        // PORTED_RVA: 0x5f0caa4
        public ProducerHandle Handle { get; }

        // PORTED_RVA: 0x5f0caac
        public string DescriptionId { get; }

        // PORTED_RVA: 0x5f0cab4
        public Producer Producer { get; }

        // PORTED_RVA: 0x5f0cabc
        public ProducerScope Scope { get; }

        // PORTED_RVA: 0x5f0b90c
        public ProducerRun(ProducerHandle handle, string descriptionId, Producer producer, ProducerScope scope)
        {
            Handle = handle;
            DescriptionId = descriptionId;
            Producer = producer;
            Scope = scope;
        }

        // PORTED_RVA: 0x5f0cac4
        public void WatchOutcome(Action<ProducerRun, ProducerOutcome> outcome)
        {
            _outcome = outcome;
            _ended = OnEnded;
            Producer.OnCompleted += _ended;
            Producer.OnFailed += _ended;
            Producer.OnStopped += _ended;
        }

        // PORTED_RVA: 0x5f0cba0
        public void StopWatchingOutcome()
        {
            if (_ended != null)
            {
                Producer.OnCompleted -= _ended;
                Producer.OnFailed -= _ended;
                Producer.OnStopped -= _ended;
            }

            _ended = null;
            _outcome = null;
        }

        // PORTED_RVA: 0x5f0cc1c
        private void OnEnded(Producer producer)
        {
            switch (producer.State)
            {
                case ProducerState.Stopped:
                    _outcome?.Invoke(this, ProducerOutcome.Stopped);
                    break;
                case ProducerState.Completed:
                    _outcome?.Invoke(this, ProducerOutcome.Completed);
                    break;
                case ProducerState.Failed:
                    _outcome?.Invoke(this, ProducerOutcome.Failed);
                    break;
            }
        }

        // PORTED_RVA: 0x5f0cc8c
        public void FreezeBlackboardLinks(ProducerFinalSnapshot snapshot)
        {
            Producer?.Context?.BlackboardLinks?.Freeze(snapshot?.Context);
        }
    }
}
