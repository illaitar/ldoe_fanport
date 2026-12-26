// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationSbyteAmountObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationSbyteAmountObjectComponentDescription : LocationSbyteObjectComponentDescription
    {
        private readonly string _amountId;

        // PORTED_RVA: 0x5fb2a54
        public LocationSbyteAmountObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amountId = descrNode.GetString("amount_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb2b94
        public override DataItem<sbyte> GetLocationResource(LocationModel location, LocationObjectModel objectModel)
        {
            string propertyId = GetPropertyId(location, objectModel, _itemId);
            sbyte defaultValue = 0;
            if (!location.SbyteDataItems.Contains(propertyId))
            {
                defaultValue = (sbyte)location.Context.References.Amounts[_amountId].Amount.Generate(location.Context.Player);
            }
            return location.SbyteDataItems.GetItem(propertyId, defaultValue);
        }
    }
}
