// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.LocationBehaviourViewDescriptionBase
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public abstract class LocationBehaviourViewDescriptionBase : TypedDescription, ILocationBehaviourViewDescription, ITypedDescription, IDescription, Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x5d1f3c0
        protected LocationBehaviourViewDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        public abstract IEnumerable<string> GetComponentViewIds();
    }
}
