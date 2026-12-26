// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterSpeedUpLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterSpeedUpLocationActionDescription : LocationActionDescriptionBase
    {
        public string TimeAmountId
        {
            // PORTED_RVA: 0x45d93b8
            get;
            // PORTED_RVA: 0x45d93c0
            private set;
        }

        // PORTED_RVA: 0x45d93c8
        public CharacterSpeedUpLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TimeAmountId = descrNode.GetString("time_amount_id", string.Empty);
        }
    }
}
