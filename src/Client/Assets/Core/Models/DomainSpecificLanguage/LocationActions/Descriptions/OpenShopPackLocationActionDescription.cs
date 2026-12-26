// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.OpenShopPackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class OpenShopPackLocationActionDescription : LocationActionDescriptionBase
    {
        public string PackId
        {
            // PORTED_RVA: 0x45dffe4
            get;
        }

        public double Delay
        {
            // PORTED_RVA: 0x45dffec
            get;
        }

        // PORTED_RVA: 0x45dfff4
        public OpenShopPackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PackId = descrNode.GetString("pack_id", string.Empty);
            Delay = descrNode.GetDouble("delay");
        }
    }
}
