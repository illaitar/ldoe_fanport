// PORTED_CLASS: Assets.Core.Models.Builder.Building.PlantBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.ToolFinder;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class PlantBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef2170
        public IToolFinder ToolFinder { get; }

        // PORTED_RVA: 0x5ef2178
        public IRequirement InventoryRequirement { get; }

        // PORTED_RVA: 0x5ef2180
        public IReward CharacterGatheringReward { get; }

        // PORTED_RVA: 0x5ef2188
        public IReward GatheringReward { get; }

        // PORTED_RVA: 0x5ef2190
        public IReward BuildingGatheredReward { get; }

        // PORTED_RVA: 0x5ef2198
        public List<PlantLevelDescription> Levels { get; }

        // PORTED_RVA: 0x5ef21a0
        public float GatheringModifier { get; }

        // PORTED_RVA: 0x5ef21a8
        public PlantBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ToolFinder = BuildTypedDescription<IToolFinder>(descrNode.GetNode("tool_finder"));
            InventoryRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("inventory_requirement"));
            CharacterGatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("character_gathering_reward"));
            BuildingGatheredReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("building_gathered_reward"));
            GatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("gathering_reward"));
            Levels = BuildLevels(descrNode.GetArray("plant_levels"));
            GatheringModifier = descrNode.GetFloat("gathering_modifier", 1f);
        }

        // PORTED_RVA: 0x5ef2878
        public PlantLevelDescription GetCurrentPlantLevel(IEntity entity)
        {
            PlantLevelDescription current = null;
            foreach (PlantLevelDescription level in Levels)
            {
                if (!level.LevelRequirement.Check(entity))
                {
                    break;
                }

                current = level;
            }

            return current;
        }

        // PORTED_RVA: 0x5ef23dc
        private List<PlantLevelDescription> BuildLevels(IList<object> rawLevels)
        {
            List<PlantLevelDescription> result = new List<PlantLevelDescription>(rawLevels.Count);
            foreach (object rawLevel in rawLevels)
            {
                IDictionary<string, object> levelNode = (IDictionary<string, object>)rawLevel;
                result.Add(new PlantLevelDescription(levelNode.GetString("id", string.Empty), levelNode));
            }

            return result;
        }
    }
}
