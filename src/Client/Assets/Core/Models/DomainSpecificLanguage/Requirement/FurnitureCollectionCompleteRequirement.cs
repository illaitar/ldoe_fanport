// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FurnitureCollectionCompleteRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FurnitureCollectionCompleteRequirement : Requirement
    {
        private readonly string _furnitureId;
        private readonly string _globalMapLocationId;
        private readonly int _locationLevel;

        // PORTED_RVA: 0x475f654
        public string FurnitureId => _furnitureId;

        // PORTED_RVA: 0x475f65c
        public string GlobalMapLocationId => _globalMapLocationId;

        // PORTED_RVA: 0x475f664
        public int LocationLevel => _locationLevel;

        // PORTED_RVA: 0x475f66c
        public FurnitureCollectionCompleteRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _furnitureId = descrNode.GetString("furniture_id", "");
            _globalMapLocationId = descrNode.GetString("global_map_location_id", "home");
            _locationLevel = descrNode.GetInt("location_level", 0);
        }

        // PORTED_RVA: 0x475f7a4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            string locationId = entity.Context.References.GlobalMaps["0"].Locations[_globalMapLocationId].LevelIds[_locationLevel];
            if (!entity.Context.GlobalMap.TryGetLocation(locationId, out LocationModel location))
            {
                return false;
            }
            foreach (IFurnitureBuilding building in location.BuilderModel.Furnitures.GetById(_furnitureId))
            {
                if (building is CollectionFurnitureBuilding collectionFurniture && collectionFurniture.Collection.IsCompleted)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
