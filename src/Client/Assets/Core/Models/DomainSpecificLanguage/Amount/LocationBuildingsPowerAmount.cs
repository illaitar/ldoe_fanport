// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationBuildingsPowerAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LocationBuildingsPowerAmount : Amount
    {
        public string LocationId
        {
            // PORTED_RVA: 0x47d811c
            get;
        }

        // PORTED_RVA: 0x47d8124
        public LocationBuildingsPowerAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationId = descrNode.GetString("location_id", string.Empty);
        }

        // PORTED_RVA: 0x47d81b4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return TryGetLocation(entity, out LocationModel locationModel) ? locationModel.CalcBasePower() : 0.0;
        }

        // PORTED_RVA: 0x47d81e8
        public bool TryGetLocation(IEntity entity, out LocationModel locationModel)
        {
            if (string.IsNullOrEmpty(LocationId))
            {
                locationModel = entity.Context.Location;
                return locationModel != null;
            }

            if (entity.Context.GlobalMap != null && entity.Context.GlobalMap.TryGetLocation(LocationId, out locationModel))
            {
                return true;
            }

            locationModel = null;
            return false;
        }
    }
}
