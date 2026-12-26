// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetResourceFromPremiumAbonementCommandNew
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetResourceFromPremiumAbonementCommandNew : ClientCommand
    {
        private readonly int _priceAmount;
        private readonly string _abonementId;
        private readonly int _levelIndex;
        private readonly string _serverResourcePairId;

        // PORTED_RVA: 0x57e1504
        public override string Type => "get_resource_from_premium_abonement";

        // PORTED_RVA: 0x57e1544
        public GetResourceFromPremiumAbonementCommandNew(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _levelIndex = initNode.GetInt("level_index", 0);
            _abonementId = initNode.GetString("abonement", "");
        }

        // PORTED_RVA: 0x57e163c
        public GetResourceFromPremiumAbonementCommandNew(Player player, string abonementId, int levelIndex, int amount, string serverResourcePairId) : base(player)
        {
            _priceAmount = amount;
            _abonementId = abonementId;
            _serverResourcePairId = serverResourcePairId;
            _levelIndex = levelIndex;
        }

        // PORTED_RVA: 0x57e1694
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e169c
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57e16a0
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e16a4
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57e1764
        public override IMessage GetMessage()
        {
            return new GetResourceCausedByLimitMessage(_priceAmount, _serverResourcePairId, "bp", "premium");
        }

        // PORTED_RVA: 0x57e1804
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _priceAmount);
            writer.NextValue();
            writer.WriteKeyValue("level_index", _levelIndex);
            writer.NextValue();
            writer.WriteKeyValue("abonement", _abonementId);
            writer.WriteDictionaryEnd();
        }
    }
}
