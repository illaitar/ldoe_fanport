// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationFloatDataAmount
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LocationFloatDataAmount : LocationDataBaseAmount
    {
        // PORTED_RVA: 0x47d85e8
        public LocationFloatDataAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d85ec
        protected override double GetDataItemValue(LocationModel locationModel, string dataId)
        {
            return locationModel.FloatDataItems.GetItem(dataId, 0f).GetValue();
        }
    }
}
