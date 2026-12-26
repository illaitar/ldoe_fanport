// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallItemModel
#pragma warning disable 0414
using System;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.InventoryItem;
using Models.Model.StallDescription;
using Models.Model.StallItem;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallItemModel : IStallItemModel
    {
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly IStallItem _stallItem;
        private readonly IStallDescription _stallDescription;
        private readonly StallItemUnlockTsModel _unlockTsModel;
        private readonly IStallSlotsModel _slotsModel;
        private readonly GenericField<IStallItem, IInventoryItemDescription> _descriptionField;
        private readonly GenericField<IStallItem, int> _amountField;
        private readonly GenericField<IStallItem, int> _priceField;
        private readonly GenericField<IStallItem, long> _tsField;
        private readonly GenericField<IStallItem, bool> _soldField;

        // PORTED_RVA: 0x8a21310
        // PORTED_RVA: 0x8a213c0
        public event Action<IStallItemModel> FastMoved;

        // PORTED_RVA: 0x8a21470
        // PORTED_RVA: 0x8a2150c
        public event Action LockExpired;

        // PORTED_RVA: 0x8a215a8
        // PORTED_RVA: 0x8a21644
        public event Action DescriptionChanged;

        // PORTED_RVA: 0x8a216e0
        // PORTED_RVA: 0x8a2177c
        public event Action AmountChanged;

        // PORTED_RVA: 0x8a21818
        // PORTED_RVA: 0x8a218b4
        public event Action PriceChanged;

        // PORTED_RVA: 0x8a21950
        // PORTED_RVA: 0x8a219ec
        public event Action TsChanged;

        // PORTED_RVA: 0x8a21a88
        // PORTED_RVA: 0x8a21b24
        public event Action SoldChanged;

        // PORTED_RVA: 0x8a22980
        public string Id => _stallItem.Id;

        // PORTED_RVA: 0x8a22a20
        public IInventoryItemDescription Item => _descriptionField.Value;

        // PORTED_RVA: 0x8a22a3c
        public int Amount => _amountField.Value;

        // PORTED_RVA: 0x8a22a58
        public int TotalPrice => _priceField.Value * _amountField.Value;

        // PORTED_RVA: 0x8a22aa0
        public int NetProfit => TotalPrice * _stallDescription.IncomePercent / 100;

        // PORTED_RVA: 0x8a22b70
        public long LockTs => _tsField.Value + _stallDescription.ItemLockPeriod;

        // PORTED_RVA: 0x8a22c34
        public bool IsLocked => !_unlockTsModel.IsElapsed;

        // PORTED_RVA: 0x8a2225c
        public bool IsSold => _soldField.Value;

        // PORTED_RVA: 0x8a21bc0
        public StallItemModel(
            IUpdater<IBattleWorldEntity> updater,
            IStallItem stallItem,
            IStallDescription stallDescription,
            ITimers timers,
            IStallSlotsModel slotsModel)
        {
            _updater = updater;
            _stallItem = stallItem;
            _stallDescription = stallDescription;
            _slotsModel = slotsModel;
            _unlockTsModel = new StallItemUnlockTsModel(_stallItem, stallDescription, timers);
            // PORTED_RVA: 0x8a22c6c
            // PORTED_RVA: 0x8a22d18
            // PORTED_RVA: 0x8a22dc4
            _descriptionField = new GenericField<IStallItem, IInventoryItemDescription>(
                updater,
                handler => stallItem.ItemChanged += handler,
                handler => stallItem.ItemChanged -= handler,
                () => stallItem.Item);
            // PORTED_RVA: 0x8a22e68
            // PORTED_RVA: 0x8a22f14
            // PORTED_RVA: 0x8a22fc0
            _amountField = new GenericField<IStallItem, int>(
                updater,
                handler => stallItem.AmountChanged += handler,
                handler => stallItem.AmountChanged -= handler,
                () => stallItem.Amount);
            // PORTED_RVA: 0x8a23064
            // PORTED_RVA: 0x8a23110
            // PORTED_RVA: 0x8a231bc
            _priceField = new GenericField<IStallItem, int>(
                updater,
                handler => stallItem.PriceChanged += handler,
                handler => stallItem.PriceChanged -= handler,
                () => stallItem.Price);
            // PORTED_RVA: 0x8a23260
            // PORTED_RVA: 0x8a23308
            // PORTED_RVA: 0x8a233b4
            _tsField = new GenericField<IStallItem, long>(
                updater,
                handler => stallItem.TsChanged += handler,
                handler => stallItem.TsChanged -= handler,
                () => stallItem.Ts);
            // PORTED_RVA: 0x8a23458
            // PORTED_RVA: 0x8a23504
            // PORTED_RVA: 0x8a235b0
            _soldField = new GenericField<IStallItem, bool>(
                updater,
                handler => stallItem.SoldChanged += handler,
                handler => stallItem.SoldChanged -= handler,
                () => stallItem.IsSold);
        }

        // PORTED_RVA: 0x8a22210
        public void FastMove()
        {
            if (!IsSold)
            {
                FastMoved?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x8a22278
        private void OnElapsed()
        {
            LockExpired?.Invoke();
        }

        // PORTED_RVA: 0x8a22294
        private void OnSoldValueChanged(string entityid, bool oldvalue, bool newvalue)
        {
            if (oldvalue != newvalue)
            {
                SoldChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a222c0
        private void OnDescriptionValueChanged(string entityid, IInventoryItemDescription oldvalue, IInventoryItemDescription newvalue)
        {
            if (oldvalue != newvalue)
            {
                DescriptionChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a222e4
        private void OnAmountValueChanged(string entityid, int oldvalue, int newvalue)
        {
            if (oldvalue != newvalue)
            {
                AmountChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a22308
        private void OnPriceValueChanged(string entityid, int oldvalue, int newvalue)
        {
            if (oldvalue != newvalue)
            {
                PriceChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a2232c
        private void OnTsValueChanged(string entityid, long oldvalue, long newvalue)
        {
            if (oldvalue != newvalue)
            {
                TsChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a22350
        public void AddListener()
        {
            _unlockTsModel.Elapsed += OnElapsed;
            _unlockTsModel.AddListeners();
            _descriptionField.ValueChanged += OnDescriptionValueChanged;
            _amountField.ValueChanged += OnAmountValueChanged;
            _priceField.ValueChanged += OnPriceValueChanged;
            _tsField.ValueChanged += OnTsValueChanged;
            _soldField.ValueChanged += OnSoldValueChanged;
            _descriptionField.AddListener();
            _amountField.AddListener();
            _priceField.AddListener();
            _tsField.AddListener();
            _soldField.AddListener();
        }

        // PORTED_RVA: 0x8a22668
        public void RemoveListener()
        {
            _unlockTsModel.Elapsed -= OnElapsed;
            _unlockTsModel.RemoveListeners();
            _descriptionField.ValueChanged -= OnDescriptionValueChanged;
            _amountField.ValueChanged -= OnAmountValueChanged;
            _priceField.ValueChanged -= OnPriceValueChanged;
            _tsField.ValueChanged -= OnTsValueChanged;
            _soldField.ValueChanged -= OnSoldValueChanged;
            _descriptionField.RemoveListener();
            _amountField.RemoveListener();
            _priceField.RemoveListener();
            _tsField.RemoveListener();
            _soldField.RemoveListener();
        }
    }
}
