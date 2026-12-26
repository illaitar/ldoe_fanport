// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationFurnitureAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocationFurnitureAmount : Amount
    {
        private readonly string _furnitureId;

        public string LocationId
        {
            // PORTED_RVA: 0x47d8668
            get;
        }

        // PORTED_RVA: 0x47d8670
        public LocationFurnitureAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _furnitureId = descrNode.GetString("furniture_id", string.Empty);
            LocationId = descrNode.GetString("location_id", "home");
        }

        // PORTED_RVA: 0x47d8754
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(LocationId, out LocationModel location))
            {
                return 0.0;
            }

            IFurnitureBuildingDescription description = entity.Context.References.BuilderFurnitures[_furnitureId];
            return location.BuilderModel.Furnitures.CountFurniture(description)
                + location.BuilderModel.WallDecors.CountFurniture(description);
        }
    }
}
