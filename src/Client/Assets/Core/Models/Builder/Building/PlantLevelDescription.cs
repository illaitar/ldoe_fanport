// PORTED_CLASS: Assets.Core.Models.Builder.Building.PlantLevelDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class PlantLevelDescription : TypedDescription
    {
        // PORTED_RVA: 0x5ef3c40
        public IRequirement LevelRequirement { get; }

        // PORTED_RVA: 0x5ef3c48
        public IRequirement BuilderInteractRequirement { get; }

        // PORTED_RVA: 0x5ef3c50
        public IRequirement PickUpRequirement { get; }

        // PORTED_RVA: 0x5ef3c58
        public IRequirement GatheringRequirement { get; }

        // PORTED_RVA: 0x5ef2a44
        public PlantLevelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LevelRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("level_requirement"));
            BuilderInteractRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement_builder_interaction"));
            PickUpRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("pick_up_requirement"));
            GatheringRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("gathering_requirement"));
        }
    }
}
