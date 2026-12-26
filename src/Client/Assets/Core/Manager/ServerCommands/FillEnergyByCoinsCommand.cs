// PORTED_CLASS: Assets.Core.Manager.ServerCommands.FillEnergyByCoinsCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class FillEnergyByCoinsCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57dc68c
        public override string Type => "fill_energy_by_coins";

        // PORTED_RVA: 0x57dc6cc
        protected override string ConverterId => "energy_for_coins";

        // PORTED_RVA: 0x57dc70c
        public FillEnergyByCoinsCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57dc710
        public FillEnergyByCoinsCommand(Player player) : base(player)
        {
        }
    }
}
