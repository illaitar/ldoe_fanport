// PORTED_CLASS: Assets.Core.Manager.ServerCommands.FillEnergyByAutoTokensCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class FillEnergyByAutoTokensCommand : ConvertResourceCommand
    {
        // PORTED_RVA: 0x57dc604
        public override string Type => "fill_energy_by_auto_tokens";

        // PORTED_RVA: 0x57dc644
        protected override string ConverterId => "energy_for_auto_tokens";

        // PORTED_RVA: 0x57dc684
        public FillEnergyByAutoTokensCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57dc688
        public FillEnergyByAutoTokensCommand(Player player) : base(player)
        {
        }
    }
}
