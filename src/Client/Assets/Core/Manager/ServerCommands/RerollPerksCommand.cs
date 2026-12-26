// PORTED_CLASS: Assets.Core.Manager.ServerCommands.RerollPerksCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class RerollPerksCommand : ClientCommand
    {
        private const string _itemAnalytics = "reroll_perks";
        private const string _currency = "coins";
        private readonly long _ts;
        private readonly string _placeAnalytics;
        private readonly int _amount;
        private readonly string _resourceId;

        // PORTED_RVA: 0x57e5410
        public override string Type => "reroll_perks";

        // PORTED_RVA: 0x57e5450
        public RerollPerksCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _ts = initNode.GetLong("ts", 0L);
            _placeAnalytics = initNode.GetString("place_analytics", "");
            _amount = initNode.GetInt("amount", 0);
        }

        // PORTED_RVA: 0x57e5550
        public RerollPerksCommand(string placeAnalytics, Player player, ISyncPrice price) : base(player)
        {
            _ts = (long)player.TsNow.Now;
            _placeAnalytics = placeAnalytics;
            _amount = (int)price.GetAmount(_player);
            _resourceId = price.ResourceId;
            CrashlyticsManager.SpendGold(_itemAnalytics);
        }

        // PORTED_RVA: 0x57e5790
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("ts", _ts);
            writer.NextValue();
            writer.WriteKeyValue("place_analytics", _placeAnalytics);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x57e5bc8
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e5bd0
        protected override void OnExecute(IValue value)
        {
            _player.Perks.SetNextRandomPerks();
            _player.Context.AnalyticsManager.SpendGoldEvent(_ts, _currency, _placeAnalytics, _itemAnalytics, _amount);
        }

        // PORTED_RVA: 0x57e5c84
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e5c88
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e5d48
        public override IMessage GetMessage()
        {
            return new DecreaseResourceMessage(_resourceId, _amount);
        }
    }
}
