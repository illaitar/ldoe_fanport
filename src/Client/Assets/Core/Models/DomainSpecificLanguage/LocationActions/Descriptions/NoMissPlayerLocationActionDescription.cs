// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.NoMissPlayerLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class NoMissPlayerLocationActionDescription : LocationActionDescriptionBase
    {
        public string NoMissStateId
        {
            // PORTED_RVA: 0x45df17c
            get;
            // PORTED_RVA: 0x45df184
            private set;
        }

        // PORTED_RVA: 0x45df18c
        public NoMissPlayerLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            NoMissStateId = descrNode.GetString("no_miss_state_id", string.Empty);
        }
    }
}
