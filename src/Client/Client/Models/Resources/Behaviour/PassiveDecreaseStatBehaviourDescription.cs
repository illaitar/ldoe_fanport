// PORTED_CLASS: Client.Models.Resources.Behaviour.PassiveDecreaseStatBehaviourDescription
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
    public sealed class PassiveDecreaseStatBehaviourDescription : Description, IStatBehaviourDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x4a2e47c
        public IAmount ProlongDuration { get; }
        // PORTED_RVA: 0x4a2e484
        public IAmount DecreaseAmount { get; }
        // PORTED_RVA: 0x4a2e48c
        public IAmount DecreasePeriod { get; }
        // PORTED_RVA: 0x4a2e494
        public double ActiveThreshold { get; }

        // PORTED_RVA: 0x4a2e49c
        public PassiveDecreaseStatBehaviourDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("type", string.Empty), descrNode)
        {
            ProlongDuration = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("prolong_duration", (object)1));
            DecreaseAmount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("decrease_amount", (object)1));
            DecreasePeriod = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("decrease_period", (object)1));
            ActiveThreshold = descrNode.GetDouble("active_threshold", 1.0);
        }

        // PORTED_RVA: 0x4a2e830
        public IStatBehaviour BuildBehaviour(IResource resource, IDictionary<string, object> initNode, IReadOnlyArguments _)
        {
            return new PassiveDecreaseStatBehaviour(resource, this, initNode);
        }
    }
}
