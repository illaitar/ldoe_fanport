// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.FurnitureCountRequirementObserver
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class FurnitureCountRequirementObserver : RequirementObserver<FurnitureCountRequirement>
    {
        private IBuilderModel _contextBuilder;

        // PORTED_RVA: 0x47adc7c
        public FurnitureCountRequirementObserver(IEntity entity, FurnitureCountRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47adcdc
        protected override void OnAttach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_requirement.LocationId, out LocationModel location))
            {
                _contextBuilder = location.BuilderModel;
                if (_contextBuilder != null)
                {
                    _contextBuilder.OnAddFurnitureBuilding += OnAddFurnitureBuilding;
                    _contextBuilder.OnRemoveFurnitureBuilding += OnRemoveFurnitureBuilding;
                    _contextBuilder.OnTranslateFurnitureBuilding += OnTranslateFurnitureBuilding;
                }
            }
        }

        // PORTED_RVA: 0x47adfe0
        private void OnTranslateFurnitureBuilding(IFurnitureBuilding arg1, int arg2, int arg3, int arg4, int arg5)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47ae078
        private void OnRemoveFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47ae07c
        private void OnAddFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47adfe4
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

        // PORTED_RVA: 0x47ae080
        protected override void OnDetach()
        {
            if (_contextBuilder != null)
            {
                _contextBuilder.OnAddFurnitureBuilding -= OnAddFurnitureBuilding;
                _contextBuilder.OnRemoveFurnitureBuilding -= OnRemoveFurnitureBuilding;
                _contextBuilder.OnTranslateFurnitureBuilding -= OnTranslateFurnitureBuilding;
            }
        }
    }
}
