// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationObjectInventoryExtensions
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public static class LocationObjectInventoryExtensions
    {
        public const string KindDefault = "default";
        public const string KindBucket = "bucket";
        private const string _defaultRefKey = "location_object_default_ref";
        private const string _bucketRefKey = "location_object_bucket_ref";

        // PORTED_RVA: 0x5fb2188
        public static IInventories GetInventory(this ILocationObject target, LocationModel location)
        {
            return Resolve(target, location, _defaultRefKey);
        }

        // PORTED_RVA: 0x5fb2690
        public static IInventories GetBucketInventory(this ILocationObject target, LocationModel location)
        {
            return Resolve(target, location, _bucketRefKey);
        }

        // PORTED_RVA: 0x5fb26e8
        public static IInventories GetInventory(this ILocationObject target, LocationModel location, string kind)
        {
            return Resolve(target, location, kind == KindBucket ? _bucketRefKey : _defaultRefKey);
        }

        // PORTED_RVA: 0x5fb21e0
        private static IInventories Resolve(ILocationObject target, LocationModel location, string key)
        {
            if (target.TryGetProperty(key, out IPrimitiveProperty<IInventories> property))
            {
                return property.Value;
            }
            LocationObjectModel owner = FindOwner(target, location, out LocationObjectInventoryComponentDescription component);
            if (owner == null)
            {
                target.SetProperty(_defaultRefKey, new NonSerializableProperty<IInventories>(null));
                target.SetProperty(_bucketRefKey, new NonSerializableProperty<IInventories>(null));
                return null;
            }
            IInventories defaultInv = component.GetDefault(owner);
            IInventories bucketInv = component.GetBucket(owner);
            target.SetProperty(_defaultRefKey, new NonSerializableProperty<IInventories>(defaultInv));
            target.SetProperty(_bucketRefKey, new NonSerializableProperty<IInventories>(bucketInv));
            return key == _defaultRefKey ? defaultInv : bucketInv;
        }

        // PORTED_RVA: 0x5fb276c
        private static LocationObjectModel FindOwner(ILocationObject target, LocationModel location, out LocationObjectInventoryComponentDescription component)
        {
            if (target is LocationObjectModel locationObject)
            {
                component = LocationModelInventoryExtensions.GetInventoryComponent(locationObject);
                if (component != null)
                {
                    return locationObject;
                }
            }
            Vector3 position = target.TryGetProperty("position", out IPrimitiveProperty<Vector3> positionProp)
                ? positionProp.Value
                : Vector3.zero;
            LocationObjectModel found = location.FindObjectWithInventory(position);
            component = found != null ? LocationModelInventoryExtensions.GetInventoryComponent(found) : null;
            return found;
        }
    }
}
