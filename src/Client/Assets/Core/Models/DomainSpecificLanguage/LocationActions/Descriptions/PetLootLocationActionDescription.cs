// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PetLootLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PetLootLocationActionDescription : SimpleLocationActionDescription
    {
        public IRequirement UseRequirement
        {
            // PORTED_RVA: 0x45e05c8
            get;
            // PORTED_RVA: 0x45e05d0
            private set;
        }

        public IReward StartReward
        {
            // PORTED_RVA: 0x45e05d8
            get;
            // PORTED_RVA: 0x45e05e0
            private set;
        }

        public IReward CancelReward
        {
            // PORTED_RVA: 0x45e05e8
            get;
            // PORTED_RVA: 0x45e05f0
            private set;
        }

        public IReward CompleteReward
        {
            // PORTED_RVA: 0x45e05f8
            get;
            // PORTED_RVA: 0x45e0600
            private set;
        }

        public List<string> PointsName
        {
            // PORTED_RVA: 0x45e0608
            get;
            // PORTED_RVA: 0x45e0610
            private set;
        }

        public IRequirement PetWearinessRequirement
        {
            // PORTED_RVA: 0x45e0618
            get;
            // PORTED_RVA: 0x45e0620
            private set;
        }

        // PORTED_RVA: 0x45e0628
        public PetLootLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("use_requirement"));
            PetWearinessRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("pet_energy_requirement"));
            StartReward = BuildTypedDescription<IReward>(descrNode.GetNode("start_reward"));
            CancelReward = BuildTypedDescription<IReward>(descrNode.GetNode("cancel_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.GetNode("complete_reward"));
            PointsName = descrNode.GetStringList("points_name");
        }
    }
}
