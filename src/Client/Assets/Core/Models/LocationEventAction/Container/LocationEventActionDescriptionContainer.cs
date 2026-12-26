// PORTED_CLASS: Assets.Core.Models.LocationEventAction.Container.LocationEventActionDescriptionContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.LocationEventAction.Container
{
    public class LocationEventActionDescriptionContainer : global::Assets.Core.Models.Description.Description, ILocationEventActionDescriptionContainer, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5ce81f4
        // PORTED_RVA: 0x5ce81fc
        public ILocationEventActionDescription LocationEventActionDescription { get; private set; }

        // PORTED_RVA: 0x5ce8178
        public LocationEventActionDescriptionContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationEventActionDescription = BuildTypedDescription<ILocationEventActionDescription>(descrNode);
        }
    }
}
