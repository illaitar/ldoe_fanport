// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadChapterCompletedRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TrophyRoadChapterCompletedRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _chapterId;
        private readonly string _partId;

        // PORTED_RVA: 0x477dc48
        public TrophyRoadChapterCompletedRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _chapterId = global::Extensions.RawNodeExtension.GetString(descrNode, "chapter_id", string.Empty);
            _partId = global::Extensions.RawNodeExtension.GetString(descrNode, "part_id", string.Empty);
        }

        // PORTED_RVA: 0x477dd30
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (!entity.Context.Player.TrophyRoad.TryGetChapter(_chapterId, out global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadChapter chapter))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(_partId))
            {
                return chapter.Parts.TryGetValue(_partId, out global::Assets.Core.Game.Dialogs.TrophyRoad.Models.ITrophyRoadChapterPart part) && part.Completed;
            }

            return chapter.Completed;
        }
    }
}
