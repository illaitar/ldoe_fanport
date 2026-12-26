// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationSByteDataAmount
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LocationSByteDataAmount : LocationDataBaseAmount
    {
        // PORTED_RVA: 0x47d8d14
        public LocationSByteDataAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d8d18
        protected override double GetDataItemValue(LocationModel locationModel, string dataId)
        {
            return locationModel.SbyteDataItems.GetItem(dataId, 0).GetValue();
        }
    }
}
