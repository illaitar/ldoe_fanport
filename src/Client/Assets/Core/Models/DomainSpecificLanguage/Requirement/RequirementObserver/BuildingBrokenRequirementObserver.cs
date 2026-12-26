// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BuildingBrokenRequirementObserver
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BuildingBrokenRequirementObserver : RequirementObserver<BuildingBrokenRequirement>
    {
        private IBuilding _building;

        // PORTED_RVA: 0x47880cc
        public BuildingBrokenRequirementObserver(IEntity entity, BuildingBrokenRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478812c
        protected override void OnAttach()
        {
            _building = _entity as IBuilding;
            if (_building != null)
            {
                _building.BrokenStateChanged += OnBrokenStateChanged;
            }
        }

        // PORTED_RVA: 0x478825c
        private void OnBrokenStateChanged(IBuilding building, bool state)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x4788260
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

        // PORTED_RVA: 0x47882f4
        protected override void OnDetach()
        {
            if (_building != null)
            {
                _building.BrokenStateChanged -= OnBrokenStateChanged;
            }
        }
    }
}
