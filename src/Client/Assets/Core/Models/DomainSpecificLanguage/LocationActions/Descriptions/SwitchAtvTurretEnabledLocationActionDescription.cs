// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SwitchAtvTurretEnabledLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    internal class SwitchAtvTurretEnabledLocationActionDescription : LocationActionDescriptionBase
    {
        public string ActionId
        {
            // PORTED_RVA: 0x45e55b8
            get;
        }

        // PORTED_RVA: 0x45e55c0
        public SwitchAtvTurretEnabledLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id");
        }
    }
}
