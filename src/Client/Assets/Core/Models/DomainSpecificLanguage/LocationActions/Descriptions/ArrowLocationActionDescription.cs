// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ArrowLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ArrowLocationActionDescription : LocationActionDescriptionBase
    {
        public int ArrowAppearsPartIndex
        {
            // PORTED_RVA: 0x45d6500
            get;
        }

        // PORTED_RVA: 0x45d6508
        public ArrowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ArrowAppearsPartIndex = descrNode.GetInt("arrow_appears_part_index", -1);
        }
    }
}
