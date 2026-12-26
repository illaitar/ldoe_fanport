// PORTED_CLASS: Assets.Core.Models.State.StateDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources.DynamicResource;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.State
{
    public class StateDescription : TypedDescription, IStateDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly DynamicResourceModifierDescription _dynamicResourceModifier;

        // PORTED_RVA: 0x5bc59b8
        public bool Serialized { get; }

        // PORTED_RVA: 0x5bc59c0
        public bool ActivateOnCreate { get; }

        // PORTED_RVA: 0x5bc59c8
        public IRequirement ActivateRequirement { get; }

        // PORTED_RVA: 0x5bc59d0
        public IRequirement DeactivateRequirement { get; }

        // PORTED_RVA: 0x5bc59d8
        public IReward ActivateReward { get; }

        // PORTED_RVA: 0x5bc59e0
        public IReward DeactivateReward { get; }

        // PORTED_RVA: 0x5bc5828
        public string DynamicResource => _dynamicResourceModifier.Resource;

        // PORTED_RVA: 0x5bc5840
        public DynamicResourceModifier DynamicResourceModifier => new DynamicResourceModifier(_dynamicResourceModifier.ModifierType, _dynamicResourceModifier.ModifierAmount, _dynamicResourceModifier.HiddenInUi);

        // PORTED_RVA: 0x5bc59e8
        public StateDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Serialized = descrNode.GetBool("serialized", true);
            ActivateOnCreate = descrNode.GetBool("activate_on_create");
            ActivateRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("activate_requirement"));
            DeactivateRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("deactivate_requirement"));
            ActivateReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("activate_reward"));
            DeactivateReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("deactivate_reward"));
            _dynamicResourceModifier = new DynamicResourceModifierDescription(descrNode.TryGetNode("modified_dynamic_resource"));
        }
    }
}
