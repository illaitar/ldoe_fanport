// PORTED_CLASS: Assets.Core.Manager.ServerCommands.GetCoinsCausedByGachaCommand
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class GetCoinsCausedByGachaCommand : GetResourceCausedByGachaCommand
    {
        // PORTED_RVA: 0x57dc714
        public override string Type => "get_coins_caused_by_gacha";

        // PORTED_RVA: 0x57dc754
        public GetCoinsCausedByGachaCommand(Player player, IDictionary<string, object> initNode) : base(player, initNode)
        {
        }

        // PORTED_RVA: 0x57dc7f0
        public GetCoinsCausedByGachaCommand(Player player, string gachaId, int amount) : base(player, gachaId, "coins", amount)
        {
        }
    }
}
