// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ChracterActivateDelayDeactivateLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ChracterActivateDelayDeactivateLocationActionDescription : CharacterStateChangeLocationActionDescription
    {
        public string DelayAmount
        {
            // PORTED_RVA: 0x45d9cd4
            get;
        }

        // PORTED_RVA: 0x45d9cdc
        public ChracterActivateDelayDeactivateLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DelayAmount = descrNode.GetString("delay_amount", string.Empty);
        }
    }
}
