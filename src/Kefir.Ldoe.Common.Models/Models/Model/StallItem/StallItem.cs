// PORTED_CLASS: Models.Model.StallItem.StallItem
using System;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.InventoryItem;

namespace Models.Model.StallItem
{
    public class StallItem : Framework.Legacy.Ecs.Model.Model, IStallItem, IModel, IProperty, IIdentified
    {
        private readonly LongProperty _ts = new LongProperty("ts", 0L);
        private readonly ISelectedModel<IInventoryItemDescription> _item;
        private readonly IntProperty _amount = new IntProperty("amount", 1);
        private readonly IntProperty _price = new IntProperty("price", 0);
        private readonly BoolProperty _isSold = new BoolProperty("is_sold", false);

        // PORTED_RVA: 0x8b41e38
        // PORTED_RVA: 0x8b41ee8
        public event Action<IStallItem, long, long> TsChanged;

        // PORTED_RVA: 0x8b41f98
        // PORTED_RVA: 0x8b42048
        public event Action<IStallItem, IInventoryItemDescription, IInventoryItemDescription> ItemChanged;

        // PORTED_RVA: 0x8b420f8
        // PORTED_RVA: 0x8b421a8
        public event Action<IStallItem, int, int> AmountChanged;

        // PORTED_RVA: 0x8b42258
        // PORTED_RVA: 0x8b42308
        public event Action<IStallItem, int, int> PriceChanged;

        // PORTED_RVA: 0x8b423b8
        // PORTED_RVA: 0x8b42468
        public event Action<IStallItem, bool, bool> SoldChanged;

        // PORTED_RVA: 0x8b426d0
        public long Ts => _ts.Value;

        // PORTED_RVA: 0x8b42718
        public IInventoryItemDescription Item => _item.Value;

        // PORTED_RVA: 0x8b427bc
        public int Amount => _amount.Value;

        // PORTED_RVA: 0x8b42804
        public int Price => _price.Value;

        // PORTED_RVA: 0x8b4284c
        public bool IsSold => _isSold.Value;

        // PORTED_RVA: 0x8b416cc
        public StallItem(string id, IEntity entity)
            : base(id, entity)
        {
            _item = new SelectedModel<IInventoryItemDescription>("item", entity, entity.Context.References.Get<IInventoryItemDescription>("inventory_items"));
            _data.AddProperty(_ts);
            _data.AddProperty(_item);
            _data.AddProperty(_amount);
            _data.AddProperty(_price);
            _data.AddProperty(_isSold);
            _ts.Updated += OnTsUpdated;
            _item.ValueChanged += OnItemChanged;
            _amount.Updated += OnAmountUpdated;
            _price.Updated += OnPriceUpdated;
            _isSold.Updated += OnSoldUpdated;
        }

        // PORTED_RVA: 0x8b42518
        private void OnTsUpdated(long oldValue, long newValue)
        {
            CallTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42570
        private void OnItemChanged(ISelectedModel<IInventoryItemDescription> item, IInventoryItemDescription oldValue, IInventoryItemDescription newValue)
        {
            CallItemChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b425c0
        private void OnAmountUpdated(int oldValue, int newValue)
        {
            CallAmountChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42618
        private void OnPriceUpdated(int oldValue, int newValue)
        {
            CallPriceChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42670
        private void OnSoldUpdated(bool oldValue, bool newValue)
        {
            CallSoldChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42544
        private void CallTsChanged(long oldValue, long newValue)
        {
            TsChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42594
        private void CallItemChanged(IInventoryItemDescription oldValue, IInventoryItemDescription newValue)
        {
            ItemChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b425ec
        private void CallAmountChanged(int oldValue, int newValue)
        {
            AmountChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b42644
        private void CallPriceChanged(int oldValue, int newValue)
        {
            PriceChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b426a0
        private void CallSoldChanged(bool oldValue, bool newValue)
        {
            SoldChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
