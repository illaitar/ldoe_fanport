// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsFromAdsCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetCoinsFromAdsCommand : ClientCommand
    {
        private readonly int _amount;
        private readonly string _actionId;
        private readonly string _serverResourcePairId;

        // PORTED_RVA: 0x57dc8b4
        public override string Type => "get_coins_from_ads";

        // PORTED_RVA: 0x57dc8f4
        public GetCoinsFromAdsCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _amount = initNode.GetInt("amount", 0);
            _actionId = initNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x57dc9b8
        public GetCoinsFromAdsCommand(Player player, string serverResourcePairId, int amount, string actionId) : base(player)
        {
            _amount = amount;
            _actionId = actionId;
            _serverResourcePairId = serverResourcePairId;
        }

        // PORTED_RVA: 0x57dca08
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57dca10
        protected override void OnExecute(IValue value)
        {
            if (!_player.References.Actions.TryGetValue(_actionId, out IActionDescription value2))
            {
                _player.Context.AnalyticsManager.SendServerCommandError(Type, _actionId);
            }
            else if (value2.Check(_player))
            {
                value2.Make(_player);
            }
        }

        // PORTED_RVA: 0x57dcbc8
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57dcbcc
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error" || value.AsString() == "limit_error";
        }

        // PORTED_RVA: 0x57dcd1c
        public override IMessage GetMessage()
        {
            return new GetResourceWithExpiringLimitMessage(_amount, _serverResourcePairId, "other", "");
        }

        // PORTED_RVA: 0x57dcdbc
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.NextValue();
            writer.WriteKeyValue("action_id", _actionId);
            writer.WriteDictionaryEnd();
        }
    }
}
