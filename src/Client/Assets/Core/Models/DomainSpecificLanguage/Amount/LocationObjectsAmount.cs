// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationObjectsAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocationObjectsAmount : Amount
    {
        private readonly string _locationObjectId;

        // PORTED_RVA: 0x47d8b20
        public LocationObjectsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _locationObjectId = descrNode.GetString("location_object_id", string.Empty);
        }

        // PORTED_RVA: 0x47d8bb0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location == null)
            {
                return 0.0;
            }

            return location.LocationObjects.Count(locationObject => locationObject.Description.Id == _locationObjectId);
        }
    }
}
