// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer.BehaviourContainer
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;

namespace Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer
{
    public class BehaviourContainer : global::Assets.Core.Models.Description.Description, IBehaviourContainer, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified
    {
        private readonly IBehaviourDescription _behaviour;

        // PORTED_RVA: 0x4673db8
        public IBehaviourDescription Behaviour => _behaviour;

        // PORTED_RVA: 0x4673d38
        public BehaviourContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _behaviour = BuildTypedDescription<IBehaviourDescription>(id, descrNode);
        }
    }
}
