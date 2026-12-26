// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.FurnitureCollectionCompleteRequirementObserver
using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class FurnitureCollectionCompleteRequirementObserver : RequirementObserver<FurnitureCollectionCompleteRequirement>
    {
        private IBuilderModel _builder;
        private readonly List<IBuildingCollection> _collections = new List<IBuildingCollection>();

        // PORTED_RVA: 0x47900e4
        public FurnitureCollectionCompleteRequirementObserver(IEntity entity, FurnitureCollectionCompleteRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4790198
        protected override void OnAttach()
        {
            string locationId = _entity.Context.References.GlobalMaps["0"].Locations[_requirement.GlobalMapLocationId].LevelIds[_requirement.LocationLevel];
            if (_entity.Context.GlobalMap.TryGetLocation(locationId, out LocationModel location) && location.BuilderModel != null)
            {
                _builder = location.BuilderModel;
                _builder.OnAddFurnitureBuilding += OnFurnitureBuildingChanged;
                _builder.OnRemoveFurnitureBuilding += OnFurnitureBuildingChanged;
                SubscribeCollections();
            }
        }

        // PORTED_RVA: 0x4790548
        private void SubscribeCollections()
        {
            foreach (IFurnitureBuilding building in _builder.Furnitures.GetById(_requirement.FurnitureId))
            {
                if (building is CollectionFurnitureBuilding collectionFurniture)
                {
                    collectionFurniture.Collection.Changed += OnCollectionChanged;
                    collectionFurniture.Collection.Completed += OnCollectionChanged;
                    _collections.Add(collectionFurniture.Collection);
                }
            }
        }

        // PORTED_RVA: 0x4790b18
        private void UnsubscribeCollections()
        {
            foreach (IBuildingCollection collection in _collections)
            {
                collection.Changed -= OnCollectionChanged;
                collection.Completed -= OnCollectionChanged;
            }
            _collections.Clear();
        }

        // PORTED_RVA: 0x4790dd8
        private void OnFurnitureBuildingChanged(IFurnitureBuilding obj)
        {
            UnsubscribeCollections();
            SubscribeCollections();
            CheckRequirement();
        }

        // PORTED_RVA: 0x4790e8c
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x4790df8
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x4790e90
        protected override void OnDetach()
        {
            UnsubscribeCollections();
            if (_builder != null)
            {
                _builder.OnAddFurnitureBuilding -= OnFurnitureBuildingChanged;
                _builder.OnRemoveFurnitureBuilding -= OnFurnitureBuildingChanged;
            }
        }
    }
}
