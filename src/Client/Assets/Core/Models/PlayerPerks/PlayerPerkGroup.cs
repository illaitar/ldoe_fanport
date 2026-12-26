// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkGroup
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkGroup
    {
        // PORTED_RVA: 0x5c96570
        public string Id { get; private set; }

        // PORTED_RVA: 0x5c96580
        public string WeightAmountId { get; private set; }

        // PORTED_RVA: 0x5c96590
        public List<string> Perks { get; private set; }

        // PORTED_RVA: 0x5c96424
        public PlayerPerkGroup(string id, IDictionary<string, object> node)
        {
            Id = id;
            WeightAmountId = node.GetString("weight_amount_id", string.Empty);
            Perks = node.GetStringList("perks");
        }
    }
}
