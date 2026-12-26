// PORTED_CLASS: Assets.Core.Manager.ServerCommands.CustomRuleResourceCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class CustomRuleResourceCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57da2f0
        public override string Type => "custom_rule_resource";

        // PORTED_RVA: 0x57da330
        protected override string ConverterId { get; }

        // PORTED_RVA: 0x57da338
        public CustomRuleResourceCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57da33c
        public CustomRuleResourceCommand(Player player, string converterId) : base(player)
        {
            ConverterId = converterId;
        }
    }
}
