// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.BindingDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class BindingDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5c35744
        public IResourceBindingsSourceDescription SourceResource { get; }

        // PORTED_RVA: 0x5c3574c
        public string TargetResource { get; }

        // PORTED_RVA: 0x5c35754
        public IReward Reward { get; }

        // PORTED_RVA: 0x5c3575c
        public IReward IncreaseReward { get; }

        // PORTED_RVA: 0x5c35764
        public IReward DecreaseReward { get; }

        // PORTED_RVA: 0x5c3576c
        public IRequirement UpdateTargetResourceRequirement { get; }

        // PORTED_RVA: 0x5c35774
        public BindingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> sourceNode = descrNode.GetNode("source_resource");
            SourceResource = FactoryManager.Factory.Build<IResourceBindingsSourceDescription>(sourceNode.GetString("type", ""), sourceNode);
            TargetResource = descrNode.GetString("target_resource", "");
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            IncreaseReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("increase_reward"));
            DecreaseReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("decrease_reward"));
            UpdateTargetResourceRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("update_target_resource_requirement"));
        }
    }
}
