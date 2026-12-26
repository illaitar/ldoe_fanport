// PORTED_CLASS: Client.Models.Users.EventModel.ExternalAvailabilityObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Users;

namespace Client.Models.Users.EventModel
{
    public sealed class ExternalAvailabilityObserver : IAvailabilityObserver
    {
        private readonly IAvailabilityObserver _externalAvailabilityObserver;

        // PORTED_RVA: 0x4a25880
        // PORTED_RVA: 0x4a25930
        public event Action<IAvailabilityObserver> GlobalTimerCompleted;

        // PORTED_RVA: 0x4a259e0
        // PORTED_RVA: 0x4a25a90
        public event Action<IAvailabilityObserver> Completed;

        // PORTED_RVA: 0x4a25b40
        // PORTED_RVA: 0x4a25bf0
        public event Action<IAvailabilityObserver> Incompleted;

        // PORTED_RVA: 0x4a25ca0
        public bool Attached => _externalAvailabilityObserver.Attached;

        // PORTED_RVA: 0x4a2090c
        public ExternalAvailabilityObserver(string globalTimerId, Player player, ExternalAvailabilityProviderDescription description)
        {
            _externalAvailabilityObserver = description.ExternalAvailabilityProvider.CreateObserver(globalTimerId, player);
        }

        // PORTED_RVA: 0x4a25d44
        public void Attach()
        {
            if (Attached)
            {
                return;
            }
            _externalAvailabilityObserver.Attach();
            _externalAvailabilityObserver.GlobalTimerCompleted += OnGlobalTimerCompleted;
            _externalAvailabilityObserver.Completed += OnExternalAvailabilityObserverChanged;
            _externalAvailabilityObserver.Incompleted += OnExternalAvailabilityObserverChanged;
        }

        // PORTED_RVA: 0x4a25fdc
        public void Detach()
        {
            if (!Attached)
            {
                return;
            }
            _externalAvailabilityObserver.GlobalTimerCompleted -= OnGlobalTimerCompleted;
            _externalAvailabilityObserver.Completed -= OnExternalAvailabilityObserverChanged;
            _externalAvailabilityObserver.Incompleted -= OnExternalAvailabilityObserverChanged;
            _externalAvailabilityObserver.Detach();
        }

        // PORTED_RVA: 0x4a26278
        public bool Check()
        {
            return _externalAvailabilityObserver.Check();
        }

        // PORTED_RVA: 0x4a2631c
        private void OnGlobalTimerCompleted(IAvailabilityObserver _)
        {
            CallGlobalTimerCompleted();
        }

        // PORTED_RVA: 0x4a2635c
        private void OnExternalAvailabilityObserverChanged(IAvailabilityObserver _)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4a26360
        private void UpdateState()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x4a2633c
        private void CallGlobalTimerCompleted()
        {
            GlobalTimerCompleted?.Invoke(this);
        }

        // PORTED_RVA: 0x4a263a0
        private void CallCompleted()
        {
            Completed?.Invoke(this);
        }

        // PORTED_RVA: 0x4a263c0
        private void CallIncompleted()
        {
            Incompleted?.Invoke(this);
        }
    }
}
