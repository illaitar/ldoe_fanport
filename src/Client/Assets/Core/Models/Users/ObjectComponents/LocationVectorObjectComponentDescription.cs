// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationVectorObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationVectorObjectComponentDescription : LocationDataItemObjectComponentDescription<Vector3>
    {
        // PORTED_RVA: 0x5fb2fb8
        public LocationVectorObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetVector3("amount", default(Vector3));
        }

        // PORTED_RVA: 0x5fb3068
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.VectorDataItems.Remove(RemovePropertyId(locationModel, objectModel, _itemId));
        }

        // PORTED_RVA: 0x5fb30e4
        public override DataItem<Vector3> GetLocationResource(LocationModel location, LocationObjectModel objectModel)
        {
            return location.VectorDataItems.GetItem(GetPropertyId(location, objectModel, _itemId), Amount);
        }
    }
}
