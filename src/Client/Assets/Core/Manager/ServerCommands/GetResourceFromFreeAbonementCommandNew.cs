// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetResourceFromFreeAbonementCommandNew
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetResourceFromFreeAbonementCommandNew : ClientCommand
    {
        private readonly int _priceAmount;
        private readonly string _abonementId;
        private readonly int _levelIndex;
        private readonly string _resourcePairId;

        // PORTED_RVA: 0x57e0d3c
        public override string Type => "get_resource_from_free_abonement";

        // PORTED_RVA: 0x57e0d7c
        public GetResourceFromFreeAbonementCommandNew(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _priceAmount = initNode.GetInt("amount", 0);
            _levelIndex = initNode.GetInt("level_index", 0);
            _abonementId = initNode.GetString("abonement", "");
        }

        // PORTED_RVA: 0x57e0e74
        public GetResourceFromFreeAbonementCommandNew(Player player, string abonementId, int levelIndex, int amount, string serverResourcePairId) : base(player)
        {
            _priceAmount = amount;
            _abonementId = abonementId;
            _resourcePairId = serverResourcePairId;
            _levelIndex = levelIndex;
        }

        // PORTED_RVA: 0x57e0ecc
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e0ed4
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57e0ed8
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e0edc
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error" || value.AsString() == "limit_error";
        }

        // PORTED_RVA: 0x57e102c
        public override IMessage GetMessage()
        {
            return new GetResourceWithExpiringLimitMessage(_priceAmount, _resourcePairId, "bp", "standart");
        }

        // PORTED_RVA: 0x57e10cc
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
