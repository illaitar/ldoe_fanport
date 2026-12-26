// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ConvertSlotMachineCoinsLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ConvertSlotMachineCoinsLocationActionDescription : LocationActionDescriptionBase
    {
        public string CoinsResource
        {
            // PORTED_RVA: 0x45daa10
            get;
        }

        // PORTED_RVA: 0x45daa18
        public ConvertSlotMachineCoinsLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CoinsResource = descrNode.GetString("coins_resource", string.Empty);
        }
    }
}
