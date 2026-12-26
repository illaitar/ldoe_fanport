// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterStyleController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterStyleController
    {
        private readonly GameManager _manager;
        private readonly NewTrophyRoadChapterContainer _view;
        private TrophyRoadChapterModel _chapter;

        // PORTED_RVA: 0x4da18f0
        public TrophyRoadChapterStyleController(GameManager manager, NewTrophyRoadChapterContainer view)
        {
            _manager = manager;
            _view = view;
        }

        // PORTED_RVA: 0x4da1934
        public void Bind(TrophyRoadChapterModel chapter)
        {
            _chapter = chapter;
        }

        // PORTED_RVA: 0x4da193c
        public void Unbind()
        {
            _chapter = null;
        }

        // PORTED_RVA: 0x4da1948
        public void Refresh()
        {
            _view.EnableInClassList("tr-chapter--locked", !_chapter.Chapter.Started);
            _view.EnableInClassList("tr-chapter--completed", _chapter.Chapter.Completed);
            _view.EnableInClassList("tr-chapter--collapsed", _chapter.IsCollapsed);
            _view.EnableInClassList("tr-chapter--toggleable", IsToggleable());
            _view.EnableInClassList("tr-chapter--premium-by-chapters", IsPremiumByChaptersMode());
        }

        // PORTED_RVA: 0x4da1b78
        private bool IsToggleable()
        {
            return TrophyRoadChapterState.IsToggleable(_chapter.Chapter, _chapter.Placement.IsFirstInSection);
        }

        // PORTED_RVA: 0x4da1b98
        private bool IsPremiumByChaptersMode()
        {
            ITrophyRoadModel trophyRoad = _manager.Player.TrophyRoad;
            return trophyRoad.Description.IsPremiumByChaptersModeRequirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                && !trophyRoad.ThereIsAnyPremium();
        }
    }
}
