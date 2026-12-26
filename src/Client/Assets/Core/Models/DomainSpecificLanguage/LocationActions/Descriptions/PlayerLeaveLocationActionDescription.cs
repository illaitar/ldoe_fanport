// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlayerLeaveLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlayerLeaveLocationActionDescription : LocationActionDescriptionBase
    {
        // PORTED_RVA: 0x45e1244
        public PlayerLeaveLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
