// PORTED_CLASS: Assets.Core.Models.Actions.ShopActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Actions
{
    public class ShopActionDescription : ActionDescription
    {
        // PORTED_RVA: 0x5f6a2e4
        // PORTED_RVA: 0x5f6a2ec
        public string PackId { get; private set; }

        // PORTED_RVA: 0x5f6a2f4
        public bool IsGooglePlayReward { get; }

        // PORTED_RVA: 0x5f6a2fc
        public ShopActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PackId = descrNode.GetString("pack_id");
            IsGooglePlayReward = descrNode.GetBool("is_google_play_reward");
        }
    }
}
