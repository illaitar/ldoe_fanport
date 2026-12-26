// PORTED_CLASS: Client.Models.Resources.Behaviour.EffectStatBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources;
using Extensions;

namespace Client.Models.Resources.Behaviour
{
    public sealed class EffectStatBehaviourDescription : Description, IStatBehaviourDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x4a2d87c
        public string EffectId { get; }
        // PORTED_RVA: 0x4a2d884
        public IAmount EffectActiveThreshold { get; }

        // PORTED_RVA: 0x4a2d88c
        public EffectStatBehaviourDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("type", string.Empty), descrNode)
        {
            EffectId = descrNode.GetString("effect_id", string.Empty);
            object thresholdNode = descrNode.GetValue<object>("effect_active_threshold");
            EffectActiveThreshold = FactoryManager.Factory.Build<IAmount>(thresholdNode, 0);
        }

        // PORTED_RVA: 0x4a2dac0
        public IStatBehaviour BuildBehaviour(IResource resource, IDictionary<string, object> _, IReadOnlyArguments arguments)
        {
            return new EffectStatBehaviour(resource, this, arguments);
        }
    }
}
