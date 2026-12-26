// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationSbyteObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationSbyteObjectComponentDescription : LocationDataItemObjectComponentDescription<sbyte>
    {
        // PORTED_RVA: 0x5fb2af0
        public LocationSbyteObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = (sbyte)descrNode.GetInt("amount", 0);
        }

        // PORTED_RVA: 0x5fb2d9c
        public override DataItem<sbyte> GetLocationResource(LocationModel location, LocationObjectModel objectModel)
        {
            return location.SbyteDataItems.GetItem(GetPropertyId(location, objectModel, _itemId), Amount);
        }

        // PORTED_RVA: 0x5fb2e2c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.SbyteDataItems.Remove(RemovePropertyId(locationModel, objectModel, _itemId));
        }
    }
}
