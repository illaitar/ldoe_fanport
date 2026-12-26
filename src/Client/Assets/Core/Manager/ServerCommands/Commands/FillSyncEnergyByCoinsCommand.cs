// PORTED_CLASS: Assets.Core.Manager.ServerCommands.Commands.FillSyncEnergyByCoinsCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands.Commands
{
    public class FillSyncEnergyByCoinsCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57f4038
        public override string Type => "fill_sync_energy_by_coins";

        // PORTED_RVA: 0x57f4078
        protected override string ConverterId => "sync_energy_for_sync_coins";

        // PORTED_RVA: 0x57f40b8
        public FillSyncEnergyByCoinsCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57f40c0
        public FillSyncEnergyByCoinsCommand(Player player) : base(player)
        {
        }
    }
}
