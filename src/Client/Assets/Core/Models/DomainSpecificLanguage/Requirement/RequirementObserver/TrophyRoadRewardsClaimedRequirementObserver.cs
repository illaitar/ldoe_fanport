// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TrophyRoadRewardsClaimedRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class TrophyRoadRewardsClaimedRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadRewardsClaimedRequirement>
    {
        private readonly global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadModel _trophyRoad;

        // PORTED_RVA: 0x47c631c
        public TrophyRoadRewardsClaimedRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadRewardsClaimedRequirement requirement)
            : base(entity, requirement)
        {
            _trophyRoad = entity.Context.Player.TrophyRoad;
        }

        // PORTED_RVA: 0x47c6414
        protected override void OnAttach()
        {
            _trophyRoad.Awarded += OnChanged;
        }

        // PORTED_RVA: 0x47c6504
        protected override void OnDetach()
        {
            _trophyRoad.Awarded -= OnChanged;
        }

        // PORTED_RVA: 0x47c65f8
        private void OnChanged()
        {
            UpdateCompletedState();
        }
    }
}
