// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationIntObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationIntObjectComponentDescription : LocationDataItemObjectComponentDescription<int>
    {
        // PORTED_RVA: 0x5fb10ec
        public float Delay { get; }

        // PORTED_RVA: 0x5fb10f4
        public int StartAmount { get; }

        // PORTED_RVA: 0x5fb10fc
        public LocationIntObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
            StartAmount = descrNode.GetInt("start_amount", Amount);
            Delay = descrNode.GetFloat("delay", 0f);
        }

        // PORTED_RVA: 0x5fb120c
        public override DataItem<int> GetLocationResource(LocationModel location, LocationObjectModel objectModel)
        {
            return location.IntDataItems.GetItem(GetPropertyId(location, objectModel, _itemId), StartAmount);
        }

        // PORTED_RVA: 0x5fb1290
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
            locationModel.IntDataItems.Remove(RemovePropertyId(locationModel, objectModel, _itemId));
        }
    }
}
