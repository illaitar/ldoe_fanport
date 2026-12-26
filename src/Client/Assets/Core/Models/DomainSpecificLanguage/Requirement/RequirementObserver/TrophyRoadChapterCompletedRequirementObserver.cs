// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TrophyRoadChapterCompletedRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class TrophyRoadChapterCompletedRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadChapterCompletedRequirement>
    {
        private readonly global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadModel _trophyRoad;

        // PORTED_RVA: 0x47c5ff4
        public TrophyRoadChapterCompletedRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadChapterCompletedRequirement requirement)
            : base(entity, requirement)
        {
            _trophyRoad = entity.Context.Player.TrophyRoad;
        }

        // PORTED_RVA: 0x47c60ec
        protected override void OnAttach()
        {
            _trophyRoad.ChapterCompleted += OnChanged;
        }

        // PORTED_RVA: 0x47c61e0
        protected override void OnDetach()
        {
            _trophyRoad.ChapterCompleted -= OnChanged;
        }

        // PORTED_RVA: 0x47c62d4
        private void OnChanged()
        {
            UpdateCompletedState();
        }
    }
}
