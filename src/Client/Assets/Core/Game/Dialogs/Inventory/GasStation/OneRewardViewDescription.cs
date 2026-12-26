// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GasStation.OneRewardViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.GasStation
{
    public class OneRewardViewDescription
    {
        // PORTED_RVA: 0x50d172c
        // PORTED_RVA: 0x50d1734
        public string NpcIcon { get; private set; }

        // PORTED_RVA: 0x50d173c
        // PORTED_RVA: 0x50d1744
        public string RewardIcon { get; private set; }

        // PORTED_RVA: 0x50d174c
        // PORTED_RVA: 0x50d1754
        public string RewardName { get; private set; }

        // PORTED_RVA: 0x50d175c
        // PORTED_RVA: 0x50d1764
        public string PriceCaption { get; private set; }

        // PORTED_RVA: 0x50d176c
        // PORTED_RVA: 0x50d1774
        public string RewardButtonLabel { get; private set; }

        // PORTED_RVA: 0x50d177c
        // PORTED_RVA: 0x50d1784
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x50d178c
        // PORTED_RVA: 0x50d1794
        public string ResourceMaxId { get; private set; }

        // PORTED_RVA: 0x50d179c
        // PORTED_RVA: 0x50d17a4
        public string ActionId { get; private set; }

        // PORTED_RVA: 0x50d17ac
        // PORTED_RVA: 0x50d17b4
        public bool DirectToInbox { get; private set; }

        // PORTED_RVA: 0x50d17bc
        // PORTED_RVA: 0x50d17c4
        public bool HidePoints { get; private set; }

        // PORTED_RVA: 0x50d0b3c
        public OneRewardViewDescription(IDictionary<string, object> descrNode)
        {
            NpcIcon = descrNode.GetString("npc_icon", string.Empty);
            RewardIcon = descrNode.GetString("reward_icon", string.Empty);
            RewardName = descrNode.GetString("reward_name", string.Empty);
            PriceCaption = descrNode.GetString("price_caption", string.Empty);
            RewardButtonLabel = descrNode.GetString("reward_button_label", string.Empty);
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            ResourceMaxId = descrNode.GetString("resource_max_id", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
            HidePoints = descrNode.GetBool("hide_points", false);
            DirectToInbox = descrNode.GetBool("direct_to_inbox", false);
        }
    }
}
