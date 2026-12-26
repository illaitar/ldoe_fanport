// PORTED_CLASS: Assets.Core.Manager.ServerCommands.HealerEnergyRewardCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class HealerEnergyRewardCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57e1c3c
        public override string Type => "healer_energy_reward";

        // PORTED_RVA: 0x57e1c7c
        protected override string ConverterId => "healer_energy_grass";

        // PORTED_RVA: 0x57e1cbc
        protected override int MaxReconnectAttempts => 3;

        // PORTED_RVA: 0x57e1cc4
        public HealerEnergyRewardCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
        }

        // PORTED_RVA: 0x57e1cc8
        public HealerEnergyRewardCommand(Player player) : base(player)
        {
        }
    }
}
