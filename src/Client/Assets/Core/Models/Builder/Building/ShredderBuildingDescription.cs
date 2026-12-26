// PORTED_CLASS: Assets.Core.Models.Builder.Building.ShredderBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ShredderBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef4cdc
        public string Workbench { get; }

        // PORTED_RVA: 0x5ef4ce4
        public IReward Reward { get; }

        // PORTED_RVA: 0x5ef4cec
        public IReward StopWorkbenchReward { get; }

        // PORTED_RVA: 0x5ef4cf4
        public IReward StartWorkbenchReward { get; }

        // PORTED_RVA: 0x5ef4cfc
        public bool CanRemoveInWorkingState { get; }

        // PORTED_RVA: 0x5ef4d04
        public ShredderBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Workbench = descrNode.GetString("workbench", string.Empty);
            IDictionary<string, object> rewardNode = descrNode.GetNode("reward");
            StartWorkbenchReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_workbench_reward"));
            StopWorkbenchReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("stop_workbench_reward"));
            Reward = BuildTypedDescription<IReward>(rewardNode);
            CanRemoveInWorkingState = descrNode.GetBool("can_remove_in_working_state", false);
        }
    }
}
