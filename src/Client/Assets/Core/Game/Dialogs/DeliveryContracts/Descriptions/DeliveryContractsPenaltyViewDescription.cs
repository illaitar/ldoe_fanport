// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsPenaltyViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractsPenaltyViewDescription
    {
        public string Type { get; }
        public string Text { get; }
        public string RewardId { get; }

        // PORTED_RVA: 0x5209e60
        public DeliveryContractsPenaltyViewDescription(IDictionary<string, object> node)
        {
            Type = node.GetString("type", "");
            Text = node.GetString("text", "");
            RewardId = node.GetString("reward_id", "");
        }
    }
}
