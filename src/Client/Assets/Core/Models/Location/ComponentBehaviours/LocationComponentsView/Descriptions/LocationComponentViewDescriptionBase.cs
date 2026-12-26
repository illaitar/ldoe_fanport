// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.LocationComponentViewDescriptionBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions
{
    public abstract class LocationComponentViewDescriptionBase : TypedDescription, ILocationComponentViewDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5d2f658
        protected LocationComponentViewDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
