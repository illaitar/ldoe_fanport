// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallPopularityModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;
using Models.Model.StallDescription;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallPopularityModel : IStallPopularityModel
    {
#pragma warning disable 0414
        private readonly IStallDescription _description;
#pragma warning restore 0414
        private readonly IField<int> _popularityField;

        // PORTED_RVA: 0x8a28170
        public event Action PopularityChanged;

        // PORTED_RVA: 0x8a282cc
        public int Popularity => _popularityField.Value;

        // PORTED_RVA: 0x8a26f64
        public StallPopularityModel(IUpdater<IBattleWorldEntity> updater, IStall stall, IStallDescription description)
        {
            _description = description;
            _popularityField = new GenericField<IStall, int>(
                updater,
                handler => stall.PopularityChanged += handler,
                handler => stall.PopularityChanged -= handler,
                () => stall.Popularity);
        }

        // PORTED_RVA: 0x8a282b0
        private void OnPopularityChange(string entityId, int oldValue, int newValue)
        {
            PopularityChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a275c0
        public void AddListener()
        {
            _popularityField.AddListener();
            _popularityField.ValueChanged += OnPopularityChange;
        }

        // PORTED_RVA: 0x8a27cf8
        public void RemoveListener()
        {
            _popularityField.RemoveListener();
            _popularityField.ValueChanged -= OnPopularityChange;
        }
    }
}
