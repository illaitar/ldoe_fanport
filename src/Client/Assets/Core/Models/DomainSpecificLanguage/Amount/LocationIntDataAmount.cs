// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationIntDataAmount
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LocationIntDataAmount : LocationDataBaseAmount
    {
        // PORTED_RVA: 0x47d8aa0
        public LocationIntDataAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d8aa4
        protected override double GetDataItemValue(LocationModel locationModel, string dataId)
        {
            return locationModel.IntDataItems.GetItem(dataId, 0).GetValue();
        }
    }
}
