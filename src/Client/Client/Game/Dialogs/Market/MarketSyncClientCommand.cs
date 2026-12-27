// PORTED_CLASS: Client.Game.Dialogs.Market.MarketSyncClientCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Content;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Value;

namespace Client.Game.Dialogs.Market
{
    public sealed class MarketSyncClientCommand : SyncClientCommand
    {
        private readonly string _actionId;
        private readonly string _marketId;
        private readonly int _poolIndex;
        private readonly int _slotIndex;
        private readonly int _itemIndex;
        private readonly string _trackingId;
        private readonly long _lastResetTs;

        // PORTED_RVA: 0x51310a8
        public override string Type => "market_sync_command";

        // PORTED_RVA: 0x51310e8
        public string MarketId => _marketId;

        // PORTED_RVA: 0x51310f0
        public MarketSyncClientCommand(Player player, IDictionary<string, object> initNode)
            : base(player, initNode)
        {
            _actionId = initNode.GetString("action", string.Empty);
            _marketId = initNode.GetString("market", string.Empty);
            _poolIndex = initNode.GetInt("pool", 0);
            _slotIndex = initNode.GetInt("slot", 0);
            _itemIndex = initNode.GetInt("item", 0);
            _trackingId = initNode.GetString("tracking_id", string.Empty);
            _lastResetTs = initNode.GetLong("last_reset_ts", 0L);
        }

        // PORTED_RVA: 0x5130818
        public MarketSyncClientCommand(
            string marketId,
            int poolIndex,
            int slotIndex,
            int itemIndex,
            string trackingId,
            long lastResetTs,
            string placeAnalytics,
            Player player,
            ISyncPriceAction action,
            Action executeCallback = default,
            Action failExecuteCallback = default,
            string itemAnalytics = "")
            : base(placeAnalytics, player, action, executeCallback, failExecuteCallback, itemAnalytics, string.Empty)
        {
            _actionId = action.Id;
            _marketId = marketId;
            _poolIndex = poolIndex;
            _slotIndex = slotIndex;
            _itemIndex = itemIndex;
            _trackingId = trackingId;
            _lastResetTs = lastResetTs;
        }

        // PORTED_RVA: 0x51312c4
        protected override void OnExecute(IValue value)
        {
            MarkSold();
            base.OnExecute(value);
        }

        // PORTED_RVA: 0x51312f0
        private void MarkSold()
        {
            if (!_player.References.ContentViews.TryGetValue(_marketId, out ContentView contentView))
            {
                return;
            }

            IDictionary<string, object> paramsNode = contentView.ParamsNode;
            MarketDialogDescription description = FactoryManager.Factory.Build<MarketDialogDescription>(
                paramsNode.GetString("type", string.Empty),
                _marketId,
                paramsNode);

            if (_poolIndex >= description.Pools.Count ||
                _itemIndex >= description.Pools[_poolIndex].Items.Count)
            {
                return;
            }

            if (!(description.Pools[_poolIndex].Items[_itemIndex] is SyncItemDescription syncItem) ||
                syncItem.PriceActionId != _actionId)
            {
                return;
            }

            MarketStorage storage = new MarketStorage(_player, _marketId);
            string poolId = _poolIndex.ToString();
            List<int> items = storage.GetItems(poolId);
            if (storage.LastResetTs == _lastResetTs &&
                _slotIndex < items.Count &&
                items[_slotIndex] == _itemIndex)
            {
                storage.SetSlotState(poolId, _slotIndex, MarketRewardCell.State.Sold);
                if (!string.IsNullOrEmpty(_trackingId) &&
                    description.UniqueItemsLimits.ContainsKey(_trackingId))
                {
                    storage.IncrementBoughtCount(_trackingId);
                }
            }
        }

        // PORTED_RVA: 0x51316cc
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            base.OnSerialize(writer, nextValue);
            writer.WriteKeyValue("market", _marketId);
            writer.WriteKeyValue("pool", _poolIndex);
            writer.WriteKeyValue("slot", _slotIndex);
            writer.WriteKeyValue("item", _itemIndex);
            writer.WriteKeyValue("tracking_id", _trackingId);
            writer.WriteKeyValue("last_reset_ts", _lastResetTs);
        }
    }
}
