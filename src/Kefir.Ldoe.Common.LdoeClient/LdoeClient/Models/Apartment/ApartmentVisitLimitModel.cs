// PORTED_CLASS: LdoeClient.Models.Apartment.ApartmentVisitLimitModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Resource.Expiring;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.ApartmentDescription;

namespace LdoeClient.Models.Apartment
{
    public class ApartmentVisitLimitModel : IApartmentVisitLimitModel
    {
        private readonly List<IExpiringResourceField> _limits;
        private bool _isVisitAvailable;

        // PORTED_RVA: 0x8a63754
        // PORTED_RVA: 0x8a637f0
        public event Action LimitsChanged;

        // PORTED_RVA: 0x8a64424
        // PORTED_RVA: 0x8a64598
        public bool IsVisitAvailable => _limits.TrueForAll(x => !x.IsMaximum);

        // PORTED_RVA: 0x8a6388c
        public ApartmentVisitLimitModel(IApartmentDescription description, IUpdater<IUserEntity> updater)
        {
            _limits = new List<IExpiringResourceField>(description.VisitLimitResources.Count());
            foreach (string resource in description.VisitLimitResources)
            {
                _limits.Add(new ExpiringResourceField(updater, updater.Entity.Resources.Get<ExpiringResource>(resource)));
            }
        }

        // PORTED_RVA: 0x8a63ef0
        public void AddListeners()
        {
            foreach (IExpiringResourceField limit in _limits)
            {
                limit.AddListener();
                limit.ValueChanged += OnValueChanged;
            }
        }

        // PORTED_RVA: 0x8a64164
        public void RemoveListeners()
        {
            foreach (IExpiringResourceField limit in _limits)
            {
                limit.RemoveListener();
                limit.ValueChanged -= OnValueChanged;
            }
        }

        // PORTED_RVA: 0x8a643e0
        private void OnValueChanged(string entityId, long oldValue, long newValue)
        {
            bool isVisitAvailable = IsVisitAvailable;
            if (_isVisitAvailable != isVisitAvailable)
            {
                _isVisitAvailable = isVisitAvailable;
                LimitsChanged?.Invoke();
            }
        }
    }
}
