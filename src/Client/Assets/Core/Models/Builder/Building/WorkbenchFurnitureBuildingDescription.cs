// PORTED_CLASS: Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Unlock;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class WorkbenchFurnitureBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef8638
        public string WorkbenchId { get; }

        // PORTED_RVA: 0x5ef8640
        public IReward StopWorkbenchReward { get; }

        // PORTED_RVA: 0x5ef8648
        public IReward StartWorkbenchReward { get; }

        // PORTED_RVA: 0x5ef8650
        public IList<LockDescriptionBase> LockDescriptions { get; }

        // PORTED_RVA: 0x5ef8630
        public WorkbenchFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WorkbenchId = descrNode.GetString("workbench", string.Empty);
            StartWorkbenchReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_workbench_reward"));
            StopWorkbenchReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("stop_workbench_reward"));
            LockDescriptions = new List<LockDescriptionBase>();
            foreach (IDictionary<string, object> lockNode in descrNode.GetNodeList("lock_descriptions"))
            {
                LockDescriptions.Add(FactoryManager.Factory.Build<LockDescriptionBase>(lockNode.GetString("type", string.Empty), lockNode));
            }
        }
    }
}
