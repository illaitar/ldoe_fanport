// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ComponentParamId
using System;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public struct ComponentParamId : IEquatable<ComponentParamId>
    {
        public readonly string UId;
        public readonly string Property;
        public readonly string Component;

        // PORTED_RVA: 0x5faf4f0
        public ComponentParamId(string uid, string component, string property)
        {
            UId = uid;
            Component = component;
            Property = property;
        }

        // PORTED_RVA: 0x5faf534
        public static bool operator ==(ComponentParamId obj1, ComponentParamId obj2)
        {
            return obj1.UId == obj2.UId && obj1.Component == obj2.Component && obj1.Property == obj2.Property;
        }

        // PORTED_RVA: 0x5faf594
        public static bool operator !=(ComponentParamId obj1, ComponentParamId obj2)
        {
            return !(obj1 == obj2);
        }

        // PORTED_RVA: 0x5faf5dc
        public bool Equals(ComponentParamId other)
        {
            return string.Equals(UId, other.UId) && string.Equals(Property, other.Property) && string.Equals(Component, other.Component);
        }

        // PORTED_RVA: 0x5faf63c
        public override bool Equals(object obj)
        {
            return obj is ComponentParamId other && Equals(other);
        }

        // PORTED_RVA: 0x5faf6cc
        public override int GetHashCode()
        {
            int hashCode = UId != null ? UId.GetHashCode() : 0;
            hashCode = (hashCode * 397) ^ (Property != null ? Property.GetHashCode() : 0);
            return (hashCode * 397) ^ (Component != null ? Component.GetHashCode() : 0);
        }

        // PORTED_RVA: 0x5faf74c
        public override string ToString()
        {
            return UId + ":" + Component + ":" + Property;
        }
    }
}
