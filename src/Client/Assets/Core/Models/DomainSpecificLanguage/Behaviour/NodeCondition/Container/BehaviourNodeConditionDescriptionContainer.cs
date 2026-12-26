// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container.BehaviourNodeConditionDescriptionContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container
{
    public class BehaviourNodeConditionDescriptionContainer : Description.Description, IBehaviourNodeConditionDescriptionContainer, IDescription, IIdentified
    {
        // PORTED_RVA: 0x46cbf7c
        public IBehaviourNodeConditionDescription BehaviourNodeConditionDescription { get; private set; }

        // PORTED_RVA: 0x46cbefc
        public BehaviourNodeConditionDescriptionContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BehaviourNodeConditionDescription = BuildTypedDescription<IBehaviourNodeConditionDescription>(id, descrNode);
        }
    }
}
