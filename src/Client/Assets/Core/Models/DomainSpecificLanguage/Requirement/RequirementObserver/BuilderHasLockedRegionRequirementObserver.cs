// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BuilderHasLockedRegionRequirementObserver
using Assets.Core.Models.Builder;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BuilderHasLockedRegionRequirementObserver : RequirementObserver<BuilderHasLockedRegionRequirement>
    {
        private IBuilderModel _builderModel;

        // PORTED_RVA: 0x4787560
        public BuilderHasLockedRegionRequirementObserver(IEntity entity, BuilderHasLockedRegionRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47875c0
        protected override void OnAttach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_requirement.LocationId, out LocationModel location))
            {
                _builderModel = location.BuilderModel;
                if (_builderModel != null)
                {
                    _builderModel.OnCellUnlocked += OnCellUnlocked;
                }
            }
        }

        // PORTED_RVA: 0x4787778
        private void OnCellUnlocked(int x, int y)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47877c0
        protected override void OnDetach()
        {
            if (_builderModel != null)
            {
                _builderModel.OnCellUnlocked -= OnCellUnlocked;
            }
        }
    }
}
