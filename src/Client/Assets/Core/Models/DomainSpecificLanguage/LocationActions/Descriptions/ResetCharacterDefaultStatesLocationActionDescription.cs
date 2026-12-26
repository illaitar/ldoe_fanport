// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ResetCharacterDefaultStatesLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ResetCharacterDefaultStatesLocationActionDescription : LocationActionDescriptionBase
    {
        public IDictionary<string, bool> States
        {
            // PORTED_RVA: 0x45e1eb4
            get;
        }

        // PORTED_RVA: 0x45e1ebc
        public ResetCharacterDefaultStatesLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            States = new Dictionary<string, bool>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("states"))
            {
                States[pair.Key] = bool.Parse(pair.Value.ToString());
            }
        }
    }
}
