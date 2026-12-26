// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ExtendedCustomRuleResourceCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public class ExtendedCustomRuleResourceCommand : CustomRuleResourceCommand
    {
        private string _actionId;

        // PORTED_RVA: 0x57dbfdc
        public ExtendedCustomRuleResourceCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
            _actionId = initNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x57dc074
        public ExtendedCustomRuleResourceCommand(Player player, string converterId, string actionId) : base(player, converterId)
        {
            _actionId = actionId;
        }

        // PORTED_RVA: 0x57dc0b4
        protected override void OnExecute(IValue value)
        {
            if (!_player.References.Actions.TryGetValue(_actionId, out IActionDescription value2))
            {
                _player.Context.AnalyticsManager.SendServerCommandError(Type, _actionId);
                return;
            }
            value2.Price.Pay(_player);
            value2.Reward.Award(_player);
        }

        // PORTED_RVA: 0x57dc35c
        public override void Serialize(ISerializeWriter writer)
        {
            if (!string.IsNullOrEmpty(Type))
            {
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("type", Type);
                writer.NextValue();
                writer.WriteKeyValue("action_id", _actionId);
                writer.WriteDictionaryEnd();
            }
        }
    }
}
