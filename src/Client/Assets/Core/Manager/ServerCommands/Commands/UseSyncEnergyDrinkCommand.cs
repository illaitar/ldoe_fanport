// PORTED_CLASS: Assets.Core.Manager.ServerCommands.Commands.UseSyncEnergyDrinkCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands.Commands
{
    public class UseSyncEnergyDrinkCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57f40c8
        public override string Type => "use_sync_energy_drink";

        // PORTED_RVA: 0x57f4108
        protected override string ConverterId => "sync_energy_for_energy_drink";

        // PORTED_RVA: 0x57f4148
        public UseSyncEnergyDrinkCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57f4150
        public UseSyncEnergyDrinkCommand(Player player) : base(player)
        {
        }
    }
}
