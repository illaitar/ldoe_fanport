// PORTED_CLASS: Assets.Core.Models.ResourceObjects.ResourceObjectDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.ToolFinder;
using Extensions;

namespace Assets.Core.Models.ResourceObjects
{
    public class ResourceObjectDescription : global::Assets.Core.Models.Description.Description
    {
        public int Health { get; }
        public float Radius { get; }
        public IReward CharacterGatheringReward { get; }
        public IReward GatheringReward { get; }
        public IToolFinder ToolFinder { get; }
        public IRequirement InventoryRequirement { get; }
        public bool PutOnWater { get; }
        public string TrapDescriptionId { get; }
        public List<string> UseCheckersId { get; }
        public float GatheringModifier { get; }

        // PORTED_RVA: 0x5c40ffc
        public ResourceObjectDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Health = descrNode.GetInt("health", 0);
            Radius = descrNode.GetFloat("radius", 0f);
            CharacterGatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("character_gathering_reward"));
            GatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("gathering_reward"));
            ToolFinder = BuildTypedDescription<IToolFinder>(descrNode.GetNode("tool_finder"));
            InventoryRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("inventory_requirement"));
            PutOnWater = descrNode.GetBool("put_on_water", false);
            TrapDescriptionId = descrNode.GetString("trap_id", "");
            UseCheckersId = descrNode.GetStringList("use_checkers");
            GatheringModifier = descrNode.GetFloat("gathering_modifier", 1f);
        }
    }
}
