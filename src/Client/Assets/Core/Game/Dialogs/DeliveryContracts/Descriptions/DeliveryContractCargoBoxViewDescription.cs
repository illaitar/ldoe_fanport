// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractCargoBoxViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractCargoBoxViewDescription
    {
        public string StackId { get; }
        public string RewardId { get; }
        public string RequirementId { get; }

        // PORTED_RVA: 0x5208adc
        public DeliveryContractCargoBoxViewDescription(IDictionary<string, object> node)
        {
            StackId = node.GetString("stack_id", "");
            RewardId = node.GetString("reward_id", "");
            RequirementId = node.GetString("requirement_id", "");
        }
    }
}
