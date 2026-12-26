// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsTrophyRoadChapterProgressDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsTrophyRoadChapterProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsTrophyRoadChapterProgressDescription>
        {
            private ITrophyRoadChapter _chapter;

            // PORTED_RVA: 0x5897750
            public Tracker(GpgsAchievementDescription achievement, GpgsTrophyRoadChapterProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x58977b0
            protected override void OnInit()
            {
                if (!TryGetChapter(out _chapter))
                {
                    return;
                }
                _chapter.OnCompleted += OnChapterCompleted;
            }

            // PORTED_RVA: 0x58979dc
            protected override void OnRefresh()
            {
                if (TryGetChapter(out ITrophyRoadChapter chapter) && chapter.Completed)
                {
                    SetProgressAtLeast(1);
                }
            }

            // PORTED_RVA: 0x5897ac0
            protected override void OnDispose()
            {
                if (_chapter == null)
                {
                    return;
                }
                _chapter.OnCompleted -= OnChapterCompleted;
                _chapter = null;
            }

            // PORTED_RVA: 0x58978b8
            private bool TryGetChapter(out ITrophyRoadChapter chapter)
            {
                chapter = null;
                if (Manager?.Player?.TrophyRoad == null)
                {
                    return false;
                }
                return Manager.Player.TrophyRoad.TryGetChapter(Description.ChapterId, out chapter);
            }

            // PORTED_RVA: 0x5897bd4
            private void OnChapterCompleted(string chapterId)
            {
                if (Description.ChapterId != chapterId)
                {
                    return;
                }
                SetProgressAtLeast(1);
            }
        }

        // PORTED_RVA: 0x5897654
        public string ChapterId { get; }

        // PORTED_RVA: 0x589765c
        public GpgsTrophyRoadChapterProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ChapterId = descrNode.GetString("chapter_id", "");
        }

        // PORTED_RVA: 0x58976e8
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
