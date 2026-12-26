// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterHeaderController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Video;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterHeaderController
    {
        private const string RewardsHeaderTerm = "sync_business_ui_best_rewards";

        private readonly GameManager _manager;
        private readonly NewTrophyRoadChapterContainer _view;
        private TrophyRoadChapterModel _chapter;
        private int _bindVersion;

        // PORTED_RVA: 0x4d7654c
        public TrophyRoadChapterHeaderController(GameManager manager, NewTrophyRoadChapterContainer view)
        {
            _manager = manager;
            _view = view;
        }

        // PORTED_RVA: 0x4d7701c
        public void Bind(TrophyRoadChapterModel chapter)
        {
            _chapter = chapter;
            _bindVersion++;
            SetImage();
        }

        // PORTED_RVA: 0x4d773bc
        public void Unbind()
        {
            _chapter = null;
            _bindVersion++;
        }

        // PORTED_RVA: 0x4d77a7c
        public void Refresh()
        {
            ApplyTexts();
            RefreshLockTitle();
        }

        // PORTED_RVA: 0x4d77b70
        public void RefreshLockTitle()
        {
            if (_chapter.Chapter.Started)
            {
                return;
            }

            ILabel lockTitleLabel = GetLockTitleLabel();
            string text = lockTitleLabel != null
                ? LocalizationManager.GetTermTranslation(
                    lockTitleLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments),
                    true, 0, true, false, null, null, true)
                : string.Empty;
            UiToolkitViewUtils.SetText(_view.LockTitle, text);
        }

        // PORTED_RVA: 0x4d793c0
        private void ApplyTexts()
        {
            UiToolkitViewUtils.SetText(
                _view.Title,
                LocalizationManager.GetTermTranslation(_chapter.Chapter.Description.Name, true, 0, true, false, null, null, true).ToUpperInvariant());
            UiToolkitViewUtils.SetText(
                _view.Description,
                LocalizationManager.GetTermTranslation(_chapter.Chapter.Description.GetCurrentDescription(_chapter.Chapter), true, 0, true, false, null, null, true));
            UiToolkitViewUtils.SetText(
                _view.RewardsHeader,
                LocalizationManager.GetTermTranslation(RewardsHeaderTerm, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x4d79618
        private void ApplyLockTitle()
        {
            ILabel lockTitleLabel = GetLockTitleLabel();
            string text = lockTitleLabel != null
                ? LocalizationManager.GetTermTranslation(
                    lockTitleLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments),
                    true, 0, true, false, null, null, true)
                : string.Empty;
            UiToolkitViewUtils.SetText(_view.LockTitle, text);
        }

        // PORTED_RVA: 0x4d797a4
        private ILabel GetLockTitleLabel()
        {
            TrophyRoadDescription description = _manager.Player.TrophyRoad.Description;
            SectionDescription section = _chapter.Placement.Section;
            if (section != null && _chapter.Placement.IsFirstInSection)
            {
                if (!section.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    return section.ChapterTitleRequirementLock;
                }
            }

            return description.ChapterTitleLock;
        }

        // PORTED_RVA: 0x4d791a0
        private void SetImage()
        {
            if (_view.Image != null)
            {
                _view.Image.style.backgroundImage = new StyleBackground(StyleKeyword.Null);
            }

            string videoView = _chapter.Chapter.Description.VideoView;
            if (string.IsNullOrEmpty(videoView))
            {
                return;
            }

            VideoViews videoViews = _manager.Player.References.VideoViews;
            if (videoViews.ContainsKey(videoView))
            {
                LoadImage(videoViews[videoView].Icon, _bindVersion);
            }
        }

        // PORTED_RVA: 0x4d79960
        private async void LoadImage(string spriteId, int bindVersion)
        {
            Sprite sprite = await _manager.LoadManager.GetSpriteAsync(spriteId);
            if (sprite != null && bindVersion == _bindVersion)
            {
                _view.Image.style.backgroundImage = new StyleBackground(Background.FromSprite(sprite));
            }
        }
    }
}
