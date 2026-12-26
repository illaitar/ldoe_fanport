// PORTED_CLASS: Assets.Core.Models.Tool.ToolDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Tool
{
    public sealed class ToolDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly IntPrivate _durabilityPrice;
        private readonly IntPrivate _toolDamage;
        private readonly IntPrivate _gatherModifier;

        // PORTED_RVA: 0x5b9bec0
        public int DurabilityPrice => _durabilityPrice.GetValue();

        // PORTED_RVA: 0x5b9c748
        public int ToolDamage => _toolDamage.GetValue();

        // PORTED_RVA: 0x5b9c760
        public int GatherModifier => _gatherModifier.GetValue();

        public float StartTime { get; }
        public float EndingTime { get; }
        public float SpeedModifier { get; }
        public IReward UseReward { get; }
        public string SiegeActionId { get; }

        // PORTED_RVA: 0x5b9c7a0
        public ToolDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _durabilityPrice = new IntPrivate(descrNode.GetInt("durability_price"));
            _toolDamage = new IntPrivate(descrNode.GetInt("tool_damage", 1));
            _gatherModifier = new IntPrivate(descrNode.GetInt("gather_modifier", 1));
            StartTime = descrNode.GetFloat("start_time");
            EndingTime = descrNode.GetFloat("ending_time");
            SpeedModifier = descrNode.GetFloat("speed_modifier");
            UseReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("use_reward"));
            SiegeActionId = descrNode.GetString("siege_action_id", "siege_c4");
        }
    }
}
