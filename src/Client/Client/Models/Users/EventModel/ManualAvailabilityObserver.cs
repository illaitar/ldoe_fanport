// PORTED_CLASS: Client.Models.Users.EventModel.ManualAvailabilityObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Client.Models.Users.EventModel
{
    public sealed class ManualAvailabilityObserver : IAvailabilityObserver
    {
        private readonly string _modelId;
        private readonly IAvailabilityObserver _providerObserver;
        private bool _lastAvailable;

        // PORTED_RVA: 0x4a263e0
        // PORTED_RVA: 0x4a26490
        public event Action<IAvailabilityObserver> GlobalTimerCompleted;

        // PORTED_RVA: 0x4a26540
        // PORTED_RVA: 0x4a265f0
        public event Action<IAvailabilityObserver> Completed;

        // PORTED_RVA: 0x4a266a0
        // PORTED_RVA: 0x4a26750
        public event Action<IAvailabilityObserver> Incompleted;

        // PORTED_RVA: 0x4a26800
        // PORTED_RVA: 0x4a26808
        public bool Attached { get; private set; }

        // PORTED_RVA: 0x4a20084
        public ManualAvailabilityObserver(string modelId, IAvailabilityObserver providerObserver)
        {
            _modelId = modelId;
            _providerObserver = providerObserver;
        }

        // PORTED_RVA: 0x4a26810
        public void Attach()
        {
            if (Attached)
            {
                return;
            }
            _providerObserver.Attach();
            _providerObserver.GlobalTimerCompleted += OnProviderGlobalTimerCompleted;
            _providerObserver.Completed += OnProviderChanged;
            _providerObserver.Incompleted += OnProviderChanged;
            EventModelManualAvailabilityHandler.Changed += OnManualChanged;
            _lastAvailable = Check();
            Attached = true;
        }

        // PORTED_RVA: 0x4a26b78
        public void Detach()
        {
            if (!Attached)
            {
                return;
            }
            EventModelManualAvailabilityHandler.Changed -= OnManualChanged;
            _providerObserver.GlobalTimerCompleted -= OnProviderGlobalTimerCompleted;
            _providerObserver.Completed -= OnProviderChanged;
            _providerObserver.Incompleted -= OnProviderChanged;
            _providerObserver.Detach();
            Attached = false;
        }

        // PORTED_RVA: 0x4a26b1c
        public bool Check()
        {
            return EventModelManualAvailabilityHandler.Check(_modelId, _providerObserver);
        }

        // PORTED_RVA: 0x4a26e74
        private void OnProviderChanged(IAvailabilityObserver _)
        {
            if (Attached && DependsOnProvider())
            {
                Raise(Check());
            }
        }

        // PORTED_RVA: 0x4a26f70
        private void OnManualChanged(string modelId)
        {
            if (Attached && modelId == _modelId)
            {
                bool available = Check();
                if (_lastAvailable != available)
                {
                    Raise(available);
                }
            }
        }

        // PORTED_RVA: 0x4a26fec
        private void OnProviderGlobalTimerCompleted(IAvailabilityObserver _)
        {
            if (Attached)
            {
                GlobalTimerCompleted?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x4a26ed0
        private bool DependsOnProvider()
        {
            (AvailabilityMode mode, _) = EventModelManualAvailabilityHandler.Get(_modelId);
            return mode != AvailabilityMode.ManualOnly && mode != AvailabilityMode.ProviderAndManual;
        }

        // PORTED_RVA: 0x4a26f3c
        private void Raise(bool available)
        {
            _lastAvailable = available;
            if (available)
            {
                Completed?.Invoke(this);
            }
            else
            {
                Incompleted?.Invoke(this);
            }
        }
    }
}
