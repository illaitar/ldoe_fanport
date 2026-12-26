// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.FurnitureRequirementObserver
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Core.Models.Builder;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class FurnitureRequirementObserver : RequirementObserver<FurnitureRequirement>
    {
        private IBuilderModel _contextBuilder;

        // PORTED_RVA: 0x47ae2d4
        public FurnitureRequirementObserver(IEntity entity, FurnitureRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47ae334
        protected override void OnAttach()
        {
            _contextBuilder = _entity.TryGet<BuilderModel>("builder");
            if (_contextBuilder != null)
            {
                _contextBuilder.OnAddFurnitureBuilding += OnAddFurnitureBuilding;
                _contextBuilder.OnRemoveFurnitureBuilding += OnRemoveFurnitureBuilding;
                _contextBuilder.OnTranslateFurnitureBuilding += OnTranslateFurnitureBuilding;
            }
        }

        // PORTED_RVA: 0x47ae644
        private void OnTranslateFurnitureBuilding(IFurnitureBuilding arg1, int arg2, int arg3, int arg4, int arg5)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47ae6dc
        private void OnRemoveFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47ae6e0
        private void OnAddFurnitureBuilding(IFurnitureBuilding obj)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47ae648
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

        // PORTED_RVA: 0x47ae6e4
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
