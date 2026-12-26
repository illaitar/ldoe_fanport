// PORTED_CLASS: LdoeClient.Models.Battle.RentingOut.RentingOutStorageModel
using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Model.Int;
using Models.Model.RentedOutStorage;
using Models.Model.RentedStoragesSettingsDescription;

namespace LdoeClient.Models.Battle.RentingOut
{
    public class RentingOutStorageModel : IRentingOutStorageModel
    {
        private readonly IInt _income;
        private readonly List<RentingOutPlanModel> _plans;

        // PORTED_RVA: 0x8a2dcac
        // PORTED_RVA: 0x8a2dd48
        public event Action IncomeChanged;

        // PORTED_RVA: 0x8a2e98c
        public IRentedStoragesSettingsDescription SettingsDescription { get; }

        // PORTED_RVA: 0x8a2e994
        public IReadOnlyList<IRentingOutPlanModel> Plans => _plans;

        // PORTED_RVA: 0x8a2e99c
        public int Income => _income.Value;

        // PORTED_RVA: 0x8a2dde4
        public RentingOutStorageModel(IUserEntity entity)
        {
            _income = entity.RentedStoragesIncome;
            _plans = new List<RentingOutPlanModel>(entity.RentedOutStorages.Count);
            foreach (IRentedOutStorage storage in entity.RentedOutStorages)
            {
                _plans.Add(new RentingOutPlanModel(storage));
            }

            SettingsDescription = entity.Context.References
                .Get<IRentedStoragesSettingsDescription>("rented_storages_settings")["0"];
        }

        // PORTED_RVA: 0x8a2e58c
        private void OnIncomeChanged(IInt model, int oldValue, int newValue)
        {
            IncomeChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a2e5a8
        public void AddListeners()
        {
            _income.ValueChanged += OnIncomeChanged;
            foreach (RentingOutPlanModel plan in _plans)
            {
                plan.AddListeners();
            }
        }

        // PORTED_RVA: 0x8a2e798
        public void RemoveListeners()
        {
            _income.ValueChanged -= OnIncomeChanged;
            foreach (RentingOutPlanModel plan in _plans)
            {
                plan.RemoveListeners();
            }
        }
    }
}
