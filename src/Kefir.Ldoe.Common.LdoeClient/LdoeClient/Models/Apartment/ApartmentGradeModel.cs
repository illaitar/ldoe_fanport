// PORTED_CLASS: LdoeClient.Models.Apartment.ApartmentGradeModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.ApartmentDescription;
using Models.Model.ApartmentGradeDescription;

namespace LdoeClient.Models.Apartment
{
    public class ApartmentGradeModel : IApartmentGradeModel
    {
        private readonly IApartmentDescription _apartmentDescription;
        private readonly IField<int> _grade;
        private readonly IField<bool> _isGradeInProgress;
        private readonly IResourceField _gold;
        private readonly IResourceField _platinum;
        private bool _isUpgradeAvailable;

        // PORTED_RVA: 0x8a61948
        // PORTED_RVA: 0x8a619e4
        public event Action GradeChanged;

        // PORTED_RVA: 0x8a61a80
        // PORTED_RVA: 0x8a61b1c
        public event Action UpgradeAvailableChanged;

        // PORTED_RVA: 0x8a62b68
        public int Grade => _grade.Value;

        // PORTED_RVA: 0x8a62c0c
        public IApartmentGradeDescription CurrentGrade => _apartmentDescription.GetGrade(_grade.Value);

        // PORTED_RVA: 0x8a62d30
        public int GradesCount => _apartmentDescription.GradesCount;

        // PORTED_RVA: 0x8a62324
        public bool IsMaxGrade => Grade == GradesCount - 1;

        // PORTED_RVA: 0x8a62dd0
        public bool IsUpgradeAvailable => _isUpgradeAvailable;

        // PORTED_RVA: 0x8a62358
        public IApartmentGradeDescription NextGrade => _apartmentDescription.GetGrade(_grade.Value + 1);

        // PORTED_RVA: 0x8a61bb8
        public ApartmentGradeModel(IUpdater<IUserEntity> updater, IResourceField gold, IResourceField platinum, IField<bool> isGradeInProgress)
        {
            _grade = new IntField(updater, updater.Entity.ApartmentGradeIndex);
            _apartmentDescription = updater.Entity.Context.References.Get<IApartmentDescription>("apartment")["0"];
            _gold = gold;
            _platinum = platinum;
            _isGradeInProgress = isGradeInProgress;
        }

        // PORTED_RVA: 0x8a62014
        private void OnValueChanged(string entityid, int oldvalue, int newvalue)
        {
            UpdateAvailable();
            GradeChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a62044
        private void UpdateAvailable()
        {
            bool isUpgradeAvailable = false;
            if (!IsMaxGrade && !_isGradeInProgress.Value)
            {
                IApartmentGradeDescription nextGrade = NextGrade;
                if (_gold.Value >= nextGrade.GoldPrice)
                {
                    isUpgradeAvailable = _platinum.Value >= nextGrade.PlatinumPrice;
                }
            }

            if (_isUpgradeAvailable != isUpgradeAvailable)
            {
                _isUpgradeAvailable = isUpgradeAvailable;
                UpgradeAvailableChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a6247c
        private void OnResourceValueChanged(string entityid, long oldvalue, long newvalue)
        {
            UpdateAvailable();
        }

        // PORTED_RVA: 0x8a62480
        private void OnGradeProgressChanged(string entityid, bool oldvalue, bool newvalue)
        {
            UpdateAvailable();
        }

        // PORTED_RVA: 0x8a62484
        public void AddListeners()
        {
            UpdateAvailable();
            _grade.AddListener();
            _grade.ValueChanged += OnValueChanged;
            _gold.ValueChanged += OnResourceValueChanged;
            _platinum.ValueChanged += OnResourceValueChanged;
            _isGradeInProgress.ValueChanged += OnGradeProgressChanged;
        }

        // PORTED_RVA: 0x8a627f0
        public void RemoveListeners()
        {
            _grade.RemoveListener();
            _grade.ValueChanged -= OnValueChanged;
            _gold.ValueChanged -= OnResourceValueChanged;
            _platinum.ValueChanged -= OnResourceValueChanged;
            _isGradeInProgress.ValueChanged -= OnGradeProgressChanged;
        }
    }
}
