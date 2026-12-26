// PORTED_CLASS: Assets.Core.Models.Builder.Building.TrapFurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class TrapFurnitureBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef5418
        public IReward UseReward { get; }

        // PORTED_RVA: 0x5ef5420
        public IReward OnCharacterEnterReward { get; }

        // PORTED_RVA: 0x5ef5428
        public IReward OnCharacterExitReward { get; }

        // PORTED_RVA: 0x5ef5430
        public TrapFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("use_reward"));
            OnCharacterEnterReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("character_enter_reward"));
            OnCharacterExitReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("character_exit_reward"));
        }
    }
}
