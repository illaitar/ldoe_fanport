// PORTED_CLASS: Client.Game.Dialogs.Market.MarketStorage
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Users;
using Extensions;

namespace Client.Game.Dialogs.Market
{
    public sealed class MarketStorage
    {
        public const string ModelId = "market_dialog";
        private const string PoolsParameter = "pools";
        private const string UniqueItemsParameter = "unique_items";
        private const string ItemsParameter = "items";
        private const string StatesParameter = "states";
        private const string LastResetTimerTs = "last_reset_timer_ts";

        private readonly PlayerStorageModel _model;
        private readonly IDictionary<string, object> _node;

        // PORTED_RVA: 0x512b314
        // PORTED_RVA: 0x512e5b0
        public long LastResetTs
        {
            get => (long)_node.GetDouble(LastResetTimerTs, 0.0);
            set
            {
                _node[LastResetTimerTs] = (double)value;
                _model.SetChanged();
            }
        }

        // PORTED_RVA: 0x512ca84
        public MarketStorage(Player player, string marketId)
        {
            _model = player.PlayerStorages.GetModel(ModelId);
            _node = _model.PropertiesNode.GetOrCreateNode(marketId, true);
        }

        // PORTED_RVA: 0x5130c04
        public static int GetBoughtCount(Player player, string marketId, string trackingId)
        {
            if (!player.PlayerStorages.HasModel(ModelId))
            {
                return 0;
            }

            PlayerStorageModel model = player.PlayerStorages.GetModel(ModelId);
            IDictionary<string, object> uniqueItems = model.PropertiesNode.TryGetNode(marketId).TryGetNode(UniqueItemsParameter);
            return uniqueItems.GetInt(trackingId, 0);
        }

        // PORTED_RVA: 0x512cb38
        public List<int> GetItems(string poolId)
        {
            return GetPoolData(poolId).GetIntList(ItemsParameter);
        }

        // PORTED_RVA: 0x512ce84
        public List<int> GetStates(string poolId)
        {
            return GetPoolData(poolId).GetIntList(StatesParameter);
        }

        // PORTED_RVA: 0x512e6b4
        public void SetPoolItems(string poolId, IReadOnlyCollection<int> itemIndices)
        {
            IDictionary<string, object> poolData = GetPoolData(poolId);
            poolData[ItemsParameter] = itemIndices;
            poolData[StatesParameter] = Enumerable.Repeat(1, itemIndices.Count).ToArray();
            _model.SetChanged();
        }

        // PORTED_RVA: 0x512ec04
        public void SetSlotState(string poolId, int slotIndex, MarketRewardCell.State state)
        {
            IDictionary<string, object> poolData = GetPoolData(poolId);
            List<int> states = GetStates(poolId);
            states[slotIndex] = (int)state;
            poolData[StatesParameter] = states;
            _model.SetChanged();
        }

        // PORTED_RVA: 0x512f248
        public int GetBoughtCount(string trackingId)
        {
            return GetUniqueItems().GetInt(trackingId, 0);
        }

        // PORTED_RVA: 0x512f144
        public void IncrementBoughtCount(string trackingId)
        {
            IDictionary<string, object> uniqueItems = GetUniqueItems();
            int count = uniqueItems.GetInt(trackingId, 0);
            uniqueItems[trackingId] = count + 1;
            _model.SetChanged();
        }

        // PORTED_RVA: 0x5130cdc
        private IDictionary<string, object> GetPoolData(string poolId)
        {
            if (!_node.ContainsKey(PoolsParameter))
            {
                _node[PoolsParameter] = _node.GetOrCreateNode(PoolsParameter, false);
            }

            IDictionary<string, object> pools = _node.GetNode(PoolsParameter);
            if (!pools.ContainsKey(poolId))
            {
                pools[poolId] = pools.GetOrCreateNode(poolId, false);
            }

            return pools.GetNode(poolId);
        }

        // PORTED_RVA: 0x5130f44
        private IDictionary<string, object> GetUniqueItems()
        {
            if (!_node.ContainsKey(UniqueItemsParameter))
            {
                _node[UniqueItemsParameter] = _node.GetOrCreateNode(UniqueItemsParameter, false);
            }

            return _node.GetNode(UniqueItemsParameter);
        }
    }
}
