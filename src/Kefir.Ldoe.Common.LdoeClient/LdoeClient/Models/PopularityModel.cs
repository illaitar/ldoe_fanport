// PORTED_CLASS: LdoeClient.Models.PopularityModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;

namespace LdoeClient.Models
{
    public class PopularityModel : IPopularityModel
    {
        private readonly IField<int> _popularityField;

        // PORTED_RVA: 0x8947f1c
        // PORTED_RVA: 0x8947fb8
        public event Action PopularityChanged;

        // PORTED_RVA: 0x89484b8
        public int Popularity => _popularityField.Value;

        // PORTED_RVA: 0x8948054
        public PopularityModel(IUpdater<IUserTempEntity> updater)
        {
            _popularityField = new IntField(updater, updater.Entity.Popularity);
        }

        // PORTED_RVA: 0x89481cc
        private void OnValueChanged(string entityid, int oldvalue, int newvalue)
        {
            PopularityChanged?.Invoke();
        }

        // PORTED_RVA: 0x89481e8
        public void AddListeners()
        {
            _popularityField.AddListener();
            _popularityField.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x894834c
        public void RemoveListeners()
        {
            _popularityField.RemoveListener();
            _popularityField.ValueChanged -= OnValueChanged;
        }
    }
}
