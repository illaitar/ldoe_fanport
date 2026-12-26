// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkSlotDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkSlotDescription : Description.Description
    {
        // PORTED_RVA: 0x5c9799c
        public string Type { get; private set; }

        // PORTED_RVA: 0x5c979ac
        public List<string> Perks { get; private set; }

        // PORTED_RVA: 0x5c979bc
        public PlayerPerkSlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Type = descrNode.GetString("type", string.Empty);
            Perks = descrNode.GetStringList("perks");
        }
    }
}
