// PORTED_CLASS: Models.Model.Transaction.Transaction
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Models.Extensions;

namespace Models.Model.Transaction
{
    public class Transaction : HybridStorageModel.HybridStorageModel
    {
        private readonly BoolProperty _isDefaultShopAction = new BoolProperty("is_default_shop_action", false);
        private readonly LongProperty _timestamp = new LongProperty("timestamp", 0L);
        private readonly LongProperty _usedIntentId = new LongProperty("used_intent_id", 0L);
        private readonly LongProperty _intentCreationTimestamp = new LongProperty("intent_creation_timestamp", 0L);
        private readonly StringProperty _storeProvider = new StringProperty("store_provider");
        private readonly StringProperty _storeProduct = new StringProperty("store_product");
        private readonly ValueProperty _payload = new ValueProperty("metadata");
        private Dictionary<string, string> _builtPayload;

        // PORTED_RVA: 0x8b3574c
        public long Timestamp => _timestamp.Value;

        // PORTED_RVA: 0x8b35794
        public long UsedIntentId => _usedIntentId.Value;

        // PORTED_RVA: 0x8b357dc
        public string StoreProvider => _storeProvider.Value;

        // PORTED_RVA: 0x8b35824
        public string StoreProduct => _storeProduct.Value;

        // PORTED_RVA: 0x8b3586c
        public Transaction(string id, IEntity entity)
            : base(id, entity)
        {
            _payload.Value = new DictionaryValue(EmptyRaw.DefaultIValue);
            AddProperties();
        }

        // PORTED_RVA: 0x8b35c9c
        public IDictionary<string, string> GetBuiltPayload()
        {
            if (_builtPayload == null)
            {
                if (_payload.Value is NullValue)
                {
                    _builtPayload = new Dictionary<string, string>();
                }
                else
                {
                    _builtPayload = _payload.Value.AsDictionary()
                        .Where(pair => !pair.Value.IsNull)
                        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.AsString());
                }
            }
            return _builtPayload;
        }

        // PORTED_RVA: 0x8b35ba4
        private void AddProperties()
        {
            AddProperty(_isDefaultShopAction);
            AddProperty(_timestamp);
            AddProperty(_usedIntentId);
            AddProperty(_intentCreationTimestamp);
            AddProperty(_storeProvider);
            AddProperty(_storeProduct);
            AddProperty(_payload);
        }
    }
}
