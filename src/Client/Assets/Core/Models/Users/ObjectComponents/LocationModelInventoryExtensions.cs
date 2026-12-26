// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationModelInventoryExtensions
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public static class LocationModelInventoryExtensions
    {
        // PORTED_RVA: 0x5fb130c
        public static LocationObjectModel FindObjectWithInventory(this LocationModel location, string objectId)
        {
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (locationObject.Description.Id == objectId && GetInventoryComponent(locationObject) != null)
                {
                    return locationObject;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5fb174c
        public static LocationObjectModel FindObjectWithInventory(this LocationModel location, Vector3 position)
        {
            LocationObjectModel result = null;
            float minSqrDist = float.MaxValue;
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (GetInventoryComponent(locationObject) == null)
                {
                    continue;
                }
                float sqrMagnitude = (locationObject.Position - position).sqrMagnitude;
                if (sqrMagnitude < minSqrDist)
                {
                    minSqrDist = sqrMagnitude;
                    result = locationObject;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5fb15b4
        internal static LocationObjectInventoryComponentDescription GetInventoryComponent(LocationObjectModel locationObject)
        {
            foreach (IObjectComponentDescription component in locationObject.Description.Components.Values)
            {
                if (component is LocationObjectInventoryComponentDescription inventoryComponent)
                {
                    return inventoryComponent;
                }
            }
            return null;
        }
    }
}
