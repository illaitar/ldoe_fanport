// PORTED_CLASS: LdoeClient.Models.Battle.Business.BusinessModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Model.Business;
using Models.Model.DescriptionCounter;
using Models.Model.Inventory;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.Battle.Business
{
    public class BusinessModel : IBusinessModel
    {
        private readonly IBusiness _business;
        private readonly IBusinessDescription _businessDescription;
        private readonly IField<int> _finishedGradesCountField;
        private string _idRecipe;
        private readonly IDictionary<string, IDictionary<int, int>> _inventories = new Dictionary<string, IDictionary<int, int>>();

        // PORTED_RVA: 0x8a5a9b8
        // PORTED_RVA: 0x8a5a714
        public event Action<int, int> GradeCountChanged;

        // PORTED_RVA: 0x8a5b340
        // PORTED_RVA: 0x8a5b3dc
        public event Action PricesUpdated;

        // PORTED_RVA: 0x8a5c594
        public int NextGrade => _business.NextGradeIndex;

        // PORTED_RVA: 0x8a5c638
        public int FinishedGradesCount => _finishedGradesCountField.Value;

        // PORTED_RVA: 0x8a5c6dc
        public bool IsMaxGrade => FinishedGradesCount >= _businessDescription.Grades.Count;

        // PORTED_RVA: 0x8a5c814
        public string LastReward => _idRecipe;

        // PORTED_RVA: 0x8a5c81c
        public IBusinessDescription Description => _businessDescription;

        // PORTED_RVA: 0x8a5c824
        public IBusinessGradeChecker BusinessGradeChecker => _business;

        // PORTED_RVA: 0x8a5c96c
        public IReadOnlyCollection<IBusinessUpgradePrice> GradeUpgradeCollection
        {
            get
            {
                IBusinessGradeDescription gradeDescription = _businessDescription.Grades[NextGrade];
                int capacity = gradeDescription.PriceItems.Count;
                if (gradeDescription.Price > 0)
                {
                    capacity++;
                }

                List<IBusinessUpgradePrice> list = new List<IBusinessUpgradePrice>(capacity);
                foreach (IDescriptionCounter<IInventoryItemDescription> priceItem in gradeDescription.PriceItems)
                {
                    list.Add(new BusinessUpgradeItemPrice(priceItem, _business.CheckItemPayed(priceItem.Description)));
                }

                if (gradeDescription.Price > 0)
                {
                    list.Add(new BusinessUpgradeResourcePrice(_businessDescription.PriceResource, gradeDescription.Price, _business.IsResourcePayed));
                }

                return list;
            }
        }

        // PORTED_RVA: 0x8a5b478
        // PORTED_RVA: 0x8a5d4a4
        // PORTED_RVA: 0x8a5d54c
        // PORTED_RVA: 0x8a5d5f8
        public BusinessModel(IUpdater<IEntity> updater, IBusiness business, IBusinessDescription businessDescription)
        {
            _business = business;
            _businessDescription = businessDescription;
            int count = _businessDescription.Grades.Count;
            for (int i = 0; i < count; i++)
            {
                foreach (IDescriptionCounter<IInventoryDescription> inventorySlot in _businessDescription.Grades[i].InventorySlots)
                {
                    if (!_inventories.ContainsKey(inventorySlot.Description.Id))
                    {
                        _inventories.Add(inventorySlot.Description.Id, new Dictionary<int, int>());
                    }

                    _inventories[inventorySlot.Description.Id].Add(i, inventorySlot.Count);
                }
            }

            _finishedGradesCountField = new GenericField<IBusiness, int>(
                updater,
                handler => business.FinishedGradesCountChanged += handler,
                handler => business.FinishedGradesCountChanged -= handler,
                () => business.FinishedGradesCount);
        }

        // PORTED_RVA: 0x8a5a874
        public bool CheckGradeFinished(int grade)
        {
            return _business.CheckGradeFinished(grade);
        }

        // PORTED_RVA: 0x8a5c0f8
        private void OnGradeChange(string entityId, int oldValue, int newValue)
        {
            if (oldValue != newValue)
            {
                GradeCountChanged?.Invoke(oldValue, newValue);
            }
        }

        // PORTED_RVA: 0x8a5c128
        private void CallPricesUpdated()
        {
            PricesUpdated?.Invoke();
        }

        // PORTED_RVA: 0x8a5c144
        public void AddListener()
        {
            _finishedGradesCountField.AddListener();
            _business.PricesUpdated += CallPricesUpdated;
            _finishedGradesCountField.ValueChanged += OnGradeChange;
        }

        // PORTED_RVA: 0x8a5c368
        public void RemoveListener()
        {
            _finishedGradesCountField.RemoveListener();
            _business.PricesUpdated -= CallPricesUpdated;
            _finishedGradesCountField.ValueChanged -= OnGradeChange;
        }

        // PORTED_RVA: 0x8a5c80c
        public void SetReward(string idRecipe)
        {
            _idRecipe = idRecipe;
        }

        // PORTED_RVA: 0x8a5c82c
        public int CalculateBusinessLevelThatUnlocksGrade(int grade)
        {
            int index = new List<int>(_business.UrgentGrades).IndexOf(grade);
            if (index != -1)
            {
                return FinishedGradesCount + index;
            }

            return grade;
        }

        // PORTED_RVA: 0x8a5d3d8
        public IDictionary<int, int> GetInventoryGrades(string key)
        {
            if (_inventories.TryGetValue(key, out IDictionary<int, int> value))
            {
                return value;
            }

            return null;
        }
    }
}
