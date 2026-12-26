// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BuilderHasUnlockedNeighbourRequirementObserver
using Assets.Core.Models.Builder;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BuilderHasUnlockedNeighbourRequirementObserver : RequirementObserver<BuilderHasUnlockedNeighbourRequirement>
    {
        private IBuilderModel _contextBuilder;

        // PORTED_RVA: 0x47878c0
        public BuilderHasUnlockedNeighbourRequirementObserver(IEntity entity, BuilderHasUnlockedNeighbourRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4787920
        protected override void OnAttach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_requirement.LocationId, out LocationModel location))
            {
                _contextBuilder = location.BuilderModel;
                if (_contextBuilder != null)
                {
                    _contextBuilder.OnCellUnlocked += OnCellUnlocked;
                }
            }
        }

        // PORTED_RVA: 0x4787ad8
        private void OnCellUnlocked(int x, int y)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x4787b20
        protected override void OnDetach()
        {
            if (_contextBuilder != null)
            {
                _contextBuilder.OnCellUnlocked -= OnCellUnlocked;
            }
        }
    }
}
