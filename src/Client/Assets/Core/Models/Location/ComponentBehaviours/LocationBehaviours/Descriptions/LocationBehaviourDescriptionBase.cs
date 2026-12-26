// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.LocationBehaviourDescriptionBase
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public abstract class LocationBehaviourDescriptionBase : TypedDescription, ILocationBehaviourDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5d3e2a4
        protected LocationBehaviourDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        public abstract IEnumerable<string> GetComponentIds();

        public abstract IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid);

        public abstract IEnumerable<string> GetComponentViewIds();
    }
}
