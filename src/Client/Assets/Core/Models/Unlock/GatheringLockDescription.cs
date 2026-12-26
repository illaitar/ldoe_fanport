// PORTED_CLASS: Assets.Core.Models.Unlock.GatheringLockDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.ToolFinder;
using Extensions;

namespace Assets.Core.Models.Unlock
{
    public class GatheringLockDescription : LockDescriptionBase
    {
        // PORTED_RVA: 0x5b7cae0
        public int Health { get; }

        // PORTED_RVA: 0x5b7cae8
        public IToolFinder ToolFinder { get; }

        // PORTED_RVA: 0x5b7caf0
        public IReward GatheringReward { get; }

        // PORTED_RVA: 0x5b7caf8
        public IReward CharacterGatheringReward { get; }

        // PORTED_RVA: 0x5b7cb00
        public IRequirement InventoryRequirement { get; }

        // PORTED_RVA: 0x5b7cb08
        public float GatheringModifier { get; }

        // PORTED_RVA: 0x5b7cb10
        public GatheringLockDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Health = descrNode.GetInt("health");
            ToolFinder = BuildTypedDescription<IToolFinder>(descrNode.TryGetNode("tool_finder"));
            GatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("gathering_reward"));
            CharacterGatheringReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("character_gathering_reward"));
            InventoryRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("inventory_requirement"));
            GatheringModifier = descrNode.GetFloat("gathering_modifier", 1f);
        }
    }
}
