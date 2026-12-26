// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationDataBaseAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class LocationDataBaseAmount : Amount
    {
        private readonly string _locationId;
        private readonly string _dataId;

        // PORTED_RVA: 0x47d8428
        protected LocationDataBaseAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _locationId = descrNode.GetString("location_id", string.Empty);
            _dataId = descrNode.GetString("data_id", string.Empty);
        }

        // PORTED_RVA: 0x47d84f8
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel location)
                ? GetDataItemValue(location, _dataId)
                : 0.0;
        }

        protected abstract double GetDataItemValue(LocationModel locationModel, string dataId);
    }
}
