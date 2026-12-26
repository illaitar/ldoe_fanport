// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromExpiringLimitCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetCoinsFromExpiringLimitCommand : ClientCommand
    {
        private readonly int _amount;
        private readonly string _serverResourcePairId;

        // PORTED_RVA: 0x57de3d8
        public override string Type => "get_coins_from_expiring_limit";

        // PORTED_RVA: 0x57de418
        public GetCoinsFromExpiringLimitCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _amount = initNode.GetInt("amount", 0);
        }

        // PORTED_RVA: 0x57de48c
        public GetCoinsFromExpiringLimitCommand(Player player, string serverResourcePairId, int amount) : base(player)
        {
            _serverResourcePairId = serverResourcePairId;
            _amount = amount;
        }

        // PORTED_RVA: 0x57de4c0
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57de4c8
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57de4cc
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57de4d0
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57de590
        public override IMessage GetMessage()
        {
            return new GetResourceWithExpiringLimitMessage(_amount, _serverResourcePairId, "dog", "corgy");
        }

        // PORTED_RVA: 0x57de630
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.WriteDictionaryEnd();
        }
    }
}
