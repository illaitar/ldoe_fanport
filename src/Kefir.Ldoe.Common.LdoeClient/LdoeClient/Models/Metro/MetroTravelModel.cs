// PORTED_CLASS: LdoeClient.Models.Metro.MetroTravelModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Maximum;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.MetroDescription;

namespace LdoeClient.Models.Metro
{
    public class MetroTravelModel : IMetroTravelModel
    {
        private readonly IMetroDescription _metroDescription;
        private readonly IResourceField _silver;
        private readonly INow _now;
        private readonly ITimers _timers;
        private readonly Dictionary<IExpiringResourceDescription, IExpiringResourceField> _metroCooldownFields =
            new Dictionary<IExpiringResourceDescription, IExpiringResourceField>();
        private readonly IResource _freeMetro;
        private readonly IMaximumResourceDescription _freeMetroDescription;
        private MetroMoveAvailableState _moveAvailableState;
        private IDisposable _timer;

        // PORTED_RVA: 0x8982d84
        // PORTED_RVA: 0x8982e34
        public event Action<MetroMoveAvailableState> MetroMoveAvailableChanged;

        // PORTED_RVA: 0x8982ee4
        // PORTED_RVA: 0x8982f80
        public event Action MetroFreeRidesChanged;

        // PORTED_RVA: 0x89842e8
        private bool HasEnoughSilver => _silver.Value >= TravelSilverPrice;

        // PORTED_RVA: 0x8983c88
        private bool IsCooldownComplete
        {
            get
            {
                foreach (var pair in _metroCooldownFields)
                {
                    if (pair.Value.Value >= pair.Key.Maximum)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        // PORTED_RVA: 0x8984bb4
        public bool IsMetroFree => _freeMetro.Amount < _freeMetroDescription.Maximum;

        // PORTED_RVA: 0x8984cdc
        public long FreeRidesAmount => _freeMetroDescription.Maximum - _freeMetro.Amount;

        // PORTED_RVA: 0x8984b10
        public int TravelSilverPrice => _metroDescription.PriceAmount;

        // PORTED_RVA: 0x8984e00
        public MetroMoveAvailableState MetroMoveAvailableState => _moveAvailableState;

        // PORTED_RVA: 0x8983efc
        public long NextTravelAvailableTs
        {
            get
            {
                long result = (long)_now.Get;
                if (!IsCooldownComplete)
                {
                    foreach (var pair in _metroCooldownFields)
                    {
                        if (pair.Value.Value >= pair.Key.Maximum && pair.Value.ExpireTs > result)
                        {
                            result = pair.Value.ExpireTs;
                        }
                    }
                }

                return result;
            }
        }

        // PORTED_RVA: 0x8984e08
        public long TravelCooldownTime
        {
            get
            {
                long diff = NextTravelAvailableTs - (long)_now.Get;
                return diff > 0 ? diff : 0L;
            }
        }

        // PORTED_RVA: 0x898301c
        public MetroTravelModel(
            IMetroDescription metroDescription,
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IResourceDescription> resourceDescriptions,
            IUpdater<IUserEntity> userUpdater,
            IResourceField silver,
            INow now,
            ITimers timers)
        {
            _metroDescription = metroDescription;
            _silver = silver;
            _now = now;
            _timers = timers;
            _freeMetro = userUpdater.Entity.Resources[metroDescription.PriceFreeExpiringResource];
            _freeMetroDescription = (IMaximumResourceDescription)_freeMetro.Description;
            foreach (var resourceId in metroDescription.ExpiringResources)
            {
                var desc = resourceDescriptions.Get<IExpiringResourceDescription>(resourceId);
                var resource = userUpdater.Entity.Resources.Get<ExpiringResource>(resourceId);
                _metroCooldownFields.Add(desc, new ExpiringResourceField(userUpdater, resource));
            }
        }

        // PORTED_RVA: 0x898392c
        private void RemoveTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x89839e4
        private void UpdateTravelState()
        {
            MetroMoveAvailableState oldState = _moveAvailableState;
            RemoveTimer();
            if (!IsCooldownComplete)
            {
                _moveAvailableState = MetroMoveAvailableState.Cooldown;
                _timer = _timers.StartTimer(NextTravelAvailableTs, OnTimeElapse);
            }
            else if (!HasEnoughSilver && !IsMetroFree)
            {
                _moveAvailableState = MetroMoveAvailableState.NoSilver;
            }
            else
            {
                _moveAvailableState = MetroMoveAvailableState.Available;
            }

            if (oldState != _moveAvailableState)
            {
                MetroMoveAvailableChanged?.Invoke(_moveAvailableState);
            }
        }

        // PORTED_RVA: 0x89843a4
        private void OnTimeElapse()
        {
            _timer = null;
            UpdateTravelState();
        }

        // PORTED_RVA: 0x89843c4
        private void OnSilverChange(string entityId, long oldValue, long newValue)
        {
            UpdateTravelState();
        }

        // PORTED_RVA: 0x89843c8
        private void OnMetroCooldownChange(string entityid, long oldvalue, long newvalue)
        {
            UpdateTravelState();
        }

        // PORTED_RVA: 0x89843cc
        private void OnFreeMetroChanged(IResource resource, long oldamount, long newamount)
        {
            UpdateTravelState();
            MetroFreeRidesChanged?.Invoke();
        }

        // PORTED_RVA: 0x89843fc
        public void AddListener()
        {
            _silver.ValueChanged += OnSilverChange;
            foreach (var field in _metroCooldownFields.Values)
            {
                field.ValueChanged += OnMetroCooldownChange;
            }

            _freeMetro.AmountChanged += OnFreeMetroChanged;
            UpdateTravelState();
        }

        // PORTED_RVA: 0x8984780
        public void RemoveListener()
        {
            _silver.ValueChanged -= OnSilverChange;
            foreach (var field in _metroCooldownFields.Values)
            {
                field.ValueChanged -= OnMetroCooldownChange;
            }

            _freeMetro.AmountChanged -= OnFreeMetroChanged;
            RemoveTimer();
        }
    }
}
