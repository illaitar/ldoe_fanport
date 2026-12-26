// PORTED_CLASS: Assets.Core.Manager.ServerCommands.AdsEnergyRewardCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class AdsEnergyRewardCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57d58c4
        public override string Type => "ads_energy_reward";

        // PORTED_RVA: 0x57d5904
        protected override string ConverterId => "refill_energy_by_ads";

        // PORTED_RVA: 0x57d5944
        protected override int MaxReconnectAttempts => 3;

        // PORTED_RVA: 0x57d594c
        public AdsEnergyRewardCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57d5954
        public AdsEnergyRewardCommand(Player player) : base(player)
        {
        }
    }
}
