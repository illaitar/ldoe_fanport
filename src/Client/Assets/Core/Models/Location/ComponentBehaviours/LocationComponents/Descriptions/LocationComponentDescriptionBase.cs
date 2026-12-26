// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.LocationComponentDescriptionBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions
{
    public abstract class LocationComponentDescriptionBase : TypedDescription, ILocationComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5d3e128
        public bool Serializable { get; }

        // PORTED_RVA: 0x5d3d9d0
        protected LocationComponentDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Serializable = descrNode.GetBool("serializable", false);
        }
    }
}
