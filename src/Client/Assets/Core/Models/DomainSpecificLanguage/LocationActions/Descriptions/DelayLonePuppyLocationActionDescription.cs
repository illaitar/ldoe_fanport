// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DelayLonePuppyLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DelayLonePuppyLocationActionDescription : DelayLocationActionDescription
    {
        public string TakePuppyActionId
        {
            // PORTED_RVA: 0x45db848
            get;
        }

        // PORTED_RVA: 0x45db850
        public DelayLonePuppyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TakePuppyActionId = descrNode.GetString("take_puppy_action_id", string.Empty);
        }
    }
}
