// PORTED_CLASS: Assets.Core.Models.Location.SimpleObjectGenerateDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class SimpleObjectGenerateDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d139f4
        public IAmount Amount { get; }
        // PORTED_RVA: 0x5d139fc
        public List<LocationObjectPlaceDescription> Places { get; }

        // PORTED_RVA: 0x5d12314
        public SimpleObjectGenerateDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", (object)0));
            Places = new List<LocationObjectPlaceDescription>();
            foreach (IDictionary<string, object> placeNode in descrNode.GetNodeList("places"))
            {
                Places.Add(new LocationObjectPlaceDescription(placeNode));
            }
        }
    }
}
