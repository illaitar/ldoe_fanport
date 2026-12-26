// PORTED_CLASS: Assets.Core.Models.Effect.EffectDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public abstract class EffectDescription : TypedDescription, IEffectDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5defd2c
        public bool CreateView { get; }

        // PORTED_RVA: 0x5defd34
        public bool Serializable { get; }

        // PORTED_RVA: 0x5defd3c
        public bool GlobalMapExecute { get; }

        // PORTED_RVA: 0x5defd44
        public bool GlobalMapImmediateComplete { get; }

        // PORTED_RVA: 0x5defd4c
        public bool SurviveDeath { get; }

        // PORTED_RVA: 0x5defd54
        public IReward StartReward { get; }

        // PORTED_RVA: 0x5defd5c
        public IReward StopReward { get; }

        // PORTED_RVA: 0x5defd64
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x5defd6c
        public IRequirement ContinueRequirement { get; }

        // PORTED_RVA: 0x5defd74
        public IRequirement ApplyEffectRequirement { get; }

        // PORTED_RVA: 0x5defd7c
        protected EffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            StopReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("stop_reward"));
            CreateView = descrNode.GetBool("create_view", false);
            Serializable = descrNode.GetBool("serializable", true);
            GlobalMapExecute = descrNode.GetBool("global_map_execute", false);
            GlobalMapImmediateComplete = descrNode.GetBool("global_map_immediate_complete", false);
            SurviveDeath = descrNode.GetBool("survive_death", false);
            Tags = new HashSet<string>(descrNode.GetStringList("tags"));
            ContinueRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("continue_requirement"));
            ApplyEffectRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("apply_effect_requirement"));
        }
    }
}
