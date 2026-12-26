// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.MovePathLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class MovePathLocationActionDescription : LocationActionDescriptionBase
    {
        public bool StrictConfirm
        {
            // PORTED_RVA: 0x45de984
            get;
        }

        // PORTED_RVA: 0x45de98c
        public MovePathLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StrictConfirm = descrNode.GetBool("strict_confirm");
        }
    }
}
