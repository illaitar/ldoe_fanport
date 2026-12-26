// PORTED_CLASS: Assets.Core.Models.LocationEvent.ExternalLocationEventDescription
using System.Collections.Generic;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class ExternalLocationEventDescription : LocationEventDescription
    {
        private readonly string _id;

        // PORTED_RVA: 0x5ce8630
        public ILocationEventDescription LocationEventDescription { get; }

        // PORTED_RVA: 0x5ce8638
        public ExternalLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _id = descrNode.GetString("id", "");
            LocationEventDescription = References.Instance.LocationEvents[_id].LocationEventDescription;
        }
    }
}
