// PORTED_CLASS: LdoeClient.Models.DailyGift.DailyGiftModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Fields;
using Models.Model.Business;
using Models.Model.DailyGift;
using Models.Model.DescriptionCounter;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.DailyGift
{
    public class DailyGiftModel : IDailyGiftModel
    {
        private readonly IDailyGift _dailyGift;
        private readonly IIntField _seed;
        private readonly IBusiness _business;
        private readonly INow _now;
        private IDailyGiftUtils _utils;
        private IEnumerable<IDescriptionCounter<IInventoryItemDescription>> _items;
        private IDescriptionCounter<IInventoryItemDescription> _predictedItem;
        private bool _businessGradeCheck;

        // PORTED_RVA: 0x89bf084
        // PORTED_RVA: 0x89bf120
        public event Action ItemsUpdated;

        // PORTED_RVA: 0x89bf1bc
        // PORTED_RVA: 0x89bf258
        public event Action AvailableUpdated;

        // PORTED_RVA: 0x89bf368
        public IDailyGiftDescription Description => _dailyGift.Description;

        // PORTED_RVA: 0x89bf408
        public bool IsAvailable => _businessGradeCheck;

        // PORTED_RVA: 0x89bf410
        public bool IsActive => _dailyGift.CheckGet(CurrentPeriod);

        // PORTED_RVA: 0x89bf600
        public long EndTs => _utils == null ? 0L : _utils.GetPeriodEndTs((long)_now.Get);

        // PORTED_RVA: 0x89bf744
        public int ItemsCount => _dailyGift.Description.CommonPools.Sum(pool => pool.Count);

        // PORTED_RVA: 0x89bf4c0
        private long CurrentPeriod => _utils == null ? 0L : _utils.GetPeriodIndex((long)_now.Get);

        // PORTED_RVA: 0x89bf2f4
        public DailyGiftModel(IDailyGift dailyGift, IIntField seed, IBusiness business, INow now)
        {
            _dailyGift = dailyGift;
            _seed = seed;
            _business = business;
            _now = now;
        }

        // PORTED_RVA: 0x89bf934
        public void SetUtils(IDailyGiftUtils utils)
        {
            _utils = utils;
            _items = InnerGetItems();
            _predictedItem = InnerPredictItem();
        }

        // PORTED_RVA: 0x89bf978
        private IEnumerable<IDescriptionCounter<IInventoryItemDescription>> InnerGetItems()
        {
            return _dailyGift.GetItems(CurrentPeriod, _seed.Value);
        }

        // PORTED_RVA: 0x89bfaac
        private IDescriptionCounter<IInventoryItemDescription> InnerPredictItem()
        {
            return _dailyGift.GetItem(CurrentPeriod, _seed.Value, out _);
        }

        // PORTED_RVA: 0x89bfbf4
        public IEnumerable<IDescriptionCounter<IInventoryItemDescription>> GetItems()
        {
            return _items ?? InnerGetItems();
        }

        // PORTED_RVA: 0x89bfc08
        public IDescriptionCounter<IInventoryItemDescription> PredictItem()
        {
            return _predictedItem ?? InnerPredictItem();
        }

        // PORTED_RVA: 0x89bfc1c
        private void OnSeedChanged(string entityId, int oldValue, int newValue)
        {
            _items = InnerGetItems();
            _predictedItem = InnerPredictItem();
            ItemsUpdated?.Invoke();
        }

        // PORTED_RVA: 0x89bfc74
        private bool CheckBusiness(IBusiness business, IDailyGift dailyGift)
        {
            return business.CheckGradeFinished(dailyGift.Description.RequiredBusinessGrade);
        }

        // PORTED_RVA: 0x89bfe04
        public void AddListener()
        {
            _seed.ValueChanged += OnSeedChanged;
            _businessGradeCheck = CheckBusiness(_business, _dailyGift);
            _business.FinishedGradesCountChanged += OnBusinessFinishedGradesCountChanged;
        }

        // PORTED_RVA: 0x89bffc4
        public void RemoveListener()
        {
            _seed.ValueChanged -= OnSeedChanged;
            _business.FinishedGradesCountChanged -= OnBusinessFinishedGradesCountChanged;
        }

        // PORTED_RVA: 0x89c0178
        private void OnBusinessFinishedGradesCountChanged(IBusiness model, int oldGrade, int newGrade)
        {
            bool oldCheck = _businessGradeCheck;
            _businessGradeCheck = CheckBusiness(_business, _dailyGift);
            if (oldCheck != _businessGradeCheck)
            {
                AvailableUpdated?.Invoke();
            }
        }
    }
}
