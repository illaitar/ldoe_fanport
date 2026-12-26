// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerWeaponPerkDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerWeaponPerkDescription : PlayerPerkDescription
    {
        // PORTED_RVA: 0x5c98e74
        public string ActionId { get; private set; }

        // PORTED_RVA: 0x5c98e84
        public float Distance { get; private set; }

        // PORTED_RVA: 0x5c98e94
        public PlayerWeaponPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            Distance = descrNode.GetFloat("distance", 0f);
        }
    }
}
