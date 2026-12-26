// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ThereAreBuildingsOnLocationRequirementObserver
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ThereAreBuildingsOnLocationRequirementObserver : RequirementObserver<ThereAreBuildingsOnLocationRequirement>
    {
        private IBuilderModel _builder;

        // PORTED_RVA: 0x47c35d4
        public ThereAreBuildingsOnLocationRequirementObserver(IEntity entity, ThereAreBuildingsOnLocationRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c3634
        protected override void OnAttach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_requirement.Location, out LocationModel location) && location.BuilderModel != null)
            {
                _builder = location.BuilderModel;
                _builder.OnAddGradeBuildingWithDescription += OnAddGradeBuilding;
                _builder.OnRemoveGradeBuildingWithDescription += OnRemoveGradeBuilding;
                _builder.OnAddWallDecorBuilding += OnAddWallDecorBuilding;
                _builder.OnRemoveWallDecorBuilding += OnRemoveWallDecorBuilding;
                _builder.OnAddFurnitureBuilding += OnAddFurnitureBuilding;
                _builder.OnRemoveFurnitureBuilding += OnRemoveFurnitureBuilding;
                _builder.OnTranslateFurnitureBuilding += OnTranslateFurnitureBuilding;
            }
        }

        // PORTED_RVA: 0x47c3bb0
        private void OnAddGradeBuilding(IGradeDescription obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c48
        private void OnRemoveGradeBuilding(IGradeDescription obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c4c
        private void OnAddWallDecorBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c50
        private void OnRemoveWallDecorBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c54
        private void OnTranslateFurnitureBuilding(IFurnitureBuilding arg1, int arg2, int arg3, int arg4, int arg5)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c58
        private void OnRemoveFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3c5c
        private void OnAddFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c3bb4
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

        // PORTED_RVA: 0x47c3c60
        protected override void OnDetach()
        {
            if (_builder != null)
            {
                _builder.OnAddGradeBuildingWithDescription -= OnAddGradeBuilding;
                _builder.OnRemoveGradeBuildingWithDescription -= OnRemoveGradeBuilding;
                _builder.OnAddWallDecorBuilding -= OnAddWallDecorBuilding;
                _builder.OnRemoveWallDecorBuilding -= OnRemoveWallDecorBuilding;
                _builder.OnAddFurnitureBuilding -= OnAddFurnitureBuilding;
                _builder.OnRemoveFurnitureBuilding -= OnRemoveFurnitureBuilding;
                _builder.OnTranslateFurnitureBuilding -= OnTranslateFurnitureBuilding;
            }
        }
    }
}
