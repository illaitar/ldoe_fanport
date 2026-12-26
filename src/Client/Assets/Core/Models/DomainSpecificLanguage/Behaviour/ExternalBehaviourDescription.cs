// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.ExternalBehaviourDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class ExternalBehaviourDescription : BehaviourDescription
    {
        private readonly string _id;

        // PORTED_RVA: 0x4679f84
        public string BehaviourId => _id;

        // PORTED_RVA: 0x4679f8c
        public ExternalBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _id = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x467a028
        public override IBehaviour GetBehaviour()
        {
            return new ExternalBehaviour(this);
        }
    }
}
