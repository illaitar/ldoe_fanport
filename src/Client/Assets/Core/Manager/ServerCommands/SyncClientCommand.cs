// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SyncClientCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public class SyncClientCommand : ClientCommand
    {
        private int _priceAmount;
        private string _resourceId;
        private ISyncPriceAction _action;
        private readonly Action _executeCallback;
        private readonly Action _failExecuteCallback;
        private readonly string _currency;
        private readonly string _itemAnalytics;
        private readonly string _itemAmountAnalytics;
        private readonly string _placeAnalytics;
        private readonly long _ts;

        // PORTED_RVA: 0x57ed864
        public override string Type => "sync_command";

        // PORTED_RVA: 0x57e5ebc
        public SyncClientCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            string key = initNode.GetString("action", "");
            _itemAnalytics = initNode.GetString("item_analytics", "");
            _itemAmountAnalytics = initNode.GetString("item_amount_analytics", "");
            _action = player.Context.References.SyncActions[key];
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
            _currency = initNode.GetString("currency", "");
        }

        // PORTED_RVA: 0x57e6110
        public SyncClientCommand(string placeAnalytics, Player player, ISyncPriceAction action, Action executeCallback = null, Action failExecuteCallback = null, string itemAnalytics = "", string itemAmountAnalytics = "") : base(player)
        {
            _action = action;
            _executeCallback = executeCallback;
            _failExecuteCallback = failExecuteCallback;
            _priceAmount = (int)_action.SyncPrice.GetAmount(player);
            _resourceId = _action.SyncPrice.ResourceId;
            _placeAnalytics = placeAnalytics;
            _itemAnalytics = itemAnalytics;
            _itemAmountAnalytics = itemAmountAnalytics;
            _ts = (long)player.TsNow.Now;
            _currency = action.GetCurrency();
            CrashlyticsManager.SpendGold(placeAnalytics ?? "");
        }

        // PORTED_RVA: 0x57ed8a4
        protected override bool Check(IValue value)
        {
            return _action.CheckRequirement(_player);
        }

        // PORTED_RVA: 0x57e65dc
        protected override void OnExecute(IValue value)
        {
            _action.Execute(_player);
            _executeCallback?.Invoke();
            if (_action.SendAnalyticsInClientCommand)
            {
                _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _priceAmount, _itemAmountAnalytics);
            }
        }

        // PORTED_RVA: 0x57ed954
        protected override void OnFailExecute()
        {
            _action.FailExecute(_player);
            _failExecuteCallback();
        }

        // PORTED_RVA: 0x57eda18
        protected override void OnDeniedExecute()
        {
            _action.FailExecute(_player);
        }

        // PORTED_RVA: 0x57edac4
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57edb84
        public override IMessage GetMessage()
        {
            return _action.GetMessage(_player);
        }

        // PORTED_RVA: 0x57e6970
        protected virtual void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("action", _action.Id);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("item_analytics", _itemAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("item_amount_analytics", _itemAmountAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("currency", _currency);
        }

        // PORTED_RVA: 0x57edc30
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            OnSerialize(writer, true);
            writer.WriteDictionaryEnd();
        }
    }
}
