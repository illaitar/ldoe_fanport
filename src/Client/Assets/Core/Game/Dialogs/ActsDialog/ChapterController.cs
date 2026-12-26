// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ChapterController
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using LdoeClient.Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ChapterController : ExpandingActsItemControllerBase<ChapterDescription>
    {
        private readonly IActDescription _actDescription;
        private readonly ChapterContainer _chapterContainer;
        private readonly IRequirement _premiumUnlockRequirement;
        private readonly ActsPanelModel _model;

        // PORTED_RVA: 0x52dc3f8
        public ChapterController(ExpandingActsItemContainer container, GameManager manager, IActDescription actDescription, ChapterDescription description, Selection<ChapterDescription> selection)
            : base(container, manager, description, selection)
        {
            _actDescription = actDescription;
            _premiumUnlockRequirement = _actDescription.PremiumUnlockRequirement;
            _model = manager.Player.ActsAndBunkers.ActModel;
            _chapterContainer = (ChapterContainer)_container;
        }

        // PORTED_RVA: 0x52dc5cc
        protected override void OnActivate()
        {
            base.OnActivate();
            _chapterContainer.MissionController.Init(_manager);
        }

        // PORTED_RVA: 0x52dc68c
        private void OnPremiumUnlocked()
        {
            _chapterContainer.RewardsNotify.DrawAvailableRewardsCount(_manager.Player.ActsAndBunkers.ActModel.GetAvailableRewardsCountForChapter(_description, _actDescription));
        }

        // PORTED_RVA: 0x52dc6f4
        private void OnMissionUpdate()
        {
            _chapterContainer.RewardCell.Draw(_manager, _description.PreviewActReward, _premiumUnlockRequirement);
            _chapterContainer.RewardsNotify.DrawAvailableRewardsCount(_manager.Player.ActsAndBunkers.ActModel.GetAvailableRewardsCountForChapter(_description, _actDescription));
        }

        // PORTED_RVA: 0x52dc784
        protected override void OnShow()
        {
            _chapterContainer.SetImage(_manager.LoadManager.GetSprite(_description.Image));
            _chapterContainer.SetLockedTerms(_description.TitleTerm, _description.DescriptionTerm, _description.GetLockedDescriptionText(_manager.Player, _manager.EntityContext.Arguments));
            _chapterContainer.SetCloseTerms(_description.TitleTerm, _description.DescriptionTerm);
            _chapterContainer.RewardsNotify.DrawAvailableRewardsCount(_manager.Player.ActsAndBunkers.ActModel.GetAvailableRewardsCountForChapter(_description, _actDescription));
        }

        // PORTED_RVA: 0x52dc8c4
        protected override void DrawLockItem()
        {
            _chapterContainer.SetImageState(1);
        }

        // PORTED_RVA: 0x52dc8f0
        protected override void DrawOpenItem()
        {
            DrawCloseItem();
            _chapterContainer.MissionController.Show(_actDescription, _description);
        }

        // PORTED_RVA: 0x52dcb18
        protected override void DrawCloseItem()
        {
            _chapterContainer.SetCompleteState(_description.CompleteRequirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? 1 : 0);
            _chapterContainer.RewardCell.Draw(_manager, _description.PreviewActReward, _premiumUnlockRequirement);
            _chapterContainer.SetImageState(0);
            _chapterContainer.MissionController.TurnOffButtons();
        }

        // PORTED_RVA: 0x52dccd0
        protected override void OnAttach()
        {
            _model.PremiumUnlocked += OnPremiumUnlocked;
            _chapterContainer.MissionController.MissionUpdate += OnMissionUpdate;
        }

        // PORTED_RVA: 0x52dce48
        protected override void OnDetach()
        {
            _model.PremiumUnlocked -= OnPremiumUnlocked;
            _chapterContainer.MissionController.MissionUpdate -= OnMissionUpdate;
        }

        // PORTED_RVA: 0x52dcfc0
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            _chapterContainer.RewardCell.Dispose();
            _chapterContainer.MissionController.Dispose();
        }
    }
}
