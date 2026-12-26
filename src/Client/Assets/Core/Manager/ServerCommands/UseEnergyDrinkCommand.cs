// PORTED_CLASS: Assets.Core.Manager.ServerCommands.UseEnergyDrinkCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class UseEnergyDrinkCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57edd4c
        public override string Type => "use_energy_drink";

        // PORTED_RVA: 0x57edd8c
        protected override string ConverterId => "energy_for_energy_drink";

        // PORTED_RVA: 0x57eddcc
        public UseEnergyDrinkCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
        }

        // PORTED_RVA: 0x57eddd4
        public UseEnergyDrinkCommand(Player player) : base(player)
        {
        }
    }
}
