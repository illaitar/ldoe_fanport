// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationFloatObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationFloatObjectComponentDescription : LocationDataItemObjectComponentDescription<float>
    {
        // PORTED_RVA: 0x5fb0df4
        public LocationFloatObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetFloat("amount", 0f);
        }

        // PORTED_RVA: 0x5fb0e98
        public override DataItem<float> GetLocationResource(LocationModel location, LocationObjectModel objectModel)
        {
            return location.FloatDataItems.GetItem(GetPropertyId(location, objectModel, _itemId), Amount);
        }

        // PORTED_RVA: 0x5fb0fb4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.FloatDataItems.Remove(RemovePropertyId(locationModel, objectModel, _itemId));
        }
    }
}
