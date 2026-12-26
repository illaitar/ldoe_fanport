// PORTED_CLASS: Assets.Core.Models.LocationEvent.Container.LocationEventDescriptionContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.LocationEvent.Container
{
    public class LocationEventDescriptionContainer : global::Assets.Core.Models.Description.Description, ILocationEventDescriptionContainer, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5ceb154
        // PORTED_RVA: 0x5ceb15c
        public ILocationEventDescription LocationEventDescription { get; private set; }

        // PORTED_RVA: 0x5ceb0d4
        public LocationEventDescriptionContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationEventDescription = BuildTypedDescription<ILocationEventDescription>(id, descrNode);
        }
    }
}
