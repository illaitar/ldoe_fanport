// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.LocationComponentBase`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public abstract class LocationComponentBase<T> : ILocationComponent, IModel, ISerializableObject where T : ILocationComponentDescription
    {
        // PORTED_RVA: 0x74574e4
        public T Description { get; }
        // PORTED_RVA: 0x74574ec
        public LocationModel Location { get; }
        // PORTED_RVA: 0x74574f4
        public EntityContext EntityContext { get; }

        // PORTED_RVA: 0x74574fc
        public bool IsSerializable => Description.Serializable;

        public abstract void Serialize(ISerializeWriter writer);

        // PORTED_RVA: 0x745759c
        protected LocationComponentBase(T description, LocationModel location, IDictionary<string, object> initNode)
        {
            Description = description;
            Location = location;
            EntityContext = location.Context;
        }

        // PORTED_RVA: 0x7457600
        public ILocationComponentDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x7457608
        public virtual void InitFromDescription()
        {
        }
    }
}
