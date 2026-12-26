// PORTED_CLASS: Assets.Core.Models.Builder.Building.DeconstructForRewardBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class DeconstructForRewardBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ee9a10
        public string CooldownTimerPrefix { get; }

        // PORTED_RVA: 0x5ee9a18
        public string CooldownGlobalTimerId { get; }

        // PORTED_RVA: 0x5ee9a20
        public float DestroyTime { get; }

        // PORTED_RVA: 0x5ee9a28
        public IAmount LossDurabilityPerUse { get; }

        // PORTED_RVA: 0x5ee9a30
        public IReward DeconstructReward { get; }

        // PORTED_RVA: 0x5ee9a38
        public List<string> DeconstructSound { get; }

        // PORTED_RVA: 0x5ee9a40
        public string DisassembleSound { get; }

        // PORTED_RVA: 0x5ee9a48
        public IDictionary<int, string> PartialDisassembleSounds { get; }

        // PORTED_RVA: 0x5ee9a50
        public DeconstructForRewardBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CooldownTimerPrefix = descrNode.GetString("cooldown_timer_prefix", string.Empty);
            CooldownGlobalTimerId = descrNode.GetString("cooldown_global_timer_id", string.Empty);
            DestroyTime = descrNode.GetFloat("destroy_time", 0f);
            LossDurabilityPerUse = BuildTypedDescription<IAmount>(descrNode.GetValue("loss_durability_per_use", (object)1));
            DeconstructReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("deconstruct_reward"));
            DeconstructSound = descrNode.GetStringList("deconstruct_sound");
            DisassembleSound = descrNode.GetString("disassemble_sound", string.Empty);
            PartialDisassembleSounds = descrNode.GetDictionaryIntString("partial_disassemble_sounds");
        }
    }
}
