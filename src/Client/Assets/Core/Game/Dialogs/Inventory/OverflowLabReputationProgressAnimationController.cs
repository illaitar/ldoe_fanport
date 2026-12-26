// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.OverflowLabReputationProgressAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class OverflowLabReputationProgressAnimationController : global::Assets.Core.Game.Dialogs.Inventory.ILabReputationProgressAnimationController
    {
        private readonly global::Assets.Core.Game.Dialogs.Inventory.Containers.LabReputationItemsContainer _container;
        private readonly global::Assets.Core.Models.Resources.IExperienceResource _experienceResource;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.HardMode.LabReputationItemsViewDescription _viewDescription;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private int _overallAddedLevels;
        private int _lastSavedExperience;

        // PORTED_RVA: 0x506994c
        public OverflowLabReputationProgressAnimationController(global::Assets.Core.Game.Dialogs.Inventory.Containers.LabReputationItemsContainer container, global::Assets.Core.Models.Resources.IExperienceResource experienceResource, global::Assets.Core.Game.Dialogs.Inventory.HardMode.LabReputationItemsViewDescription viewDescription, global::Assets.Core.Manager.GameManager manager)
        {
            _container = container;
            _experienceResource = experienceResource;
            _viewDescription = viewDescription;
            _manager = manager;
        }

        // PORTED_RVA: 0x506d0b4
        public void Show()
        {
            _lastSavedExperience = (int)_experienceResource.GetAmount();
            int levelIndex = _experienceResource.GetLevelIndex(_lastSavedExperience, false);
            float progress = _experienceResource.GetExperienceProgressToNextLevel(levelIndex, _lastSavedExperience).Item4;
            _container.OverflowSpriteFeelAnimation.PlayImmediately(progress);
            _container.UpLevelNotifyAnimation.StopAndReset();
            _container.CurrentLevelColorAnimation.StopAndReset();
            _container.CurrentLevelScaleAnimation.StopAndReset();
            UpdateProgressText();
        }

        // PORTED_RVA: 0x506d5f8
        public void UpdateProgress()
        {
            int currentExperience = (int)_experienceResource.GetAmount();
            if (currentExperience == _lastSavedExperience)
            {
                return;
            }
            AnimateNewExperience(currentExperience, _lastSavedExperience);
        }

        // PORTED_RVA: 0x506d7b4
        public void Hide()
        {
            _container.OverflowSpriteFeelAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x506d6d4
        private void AnimateNewExperience(int currentExperience, int lastSavedExperience)
        {
            var (addedProgress, addedLevels) = _experienceResource.GetLevelsProgressDifference(currentExperience, lastSavedExperience);
            _overallAddedLevels += addedLevels;
            AnimateLevelUp(addedProgress, _overallAddedLevels, addedLevels);
            _lastSavedExperience = currentExperience;
        }

        // PORTED_RVA: 0x506d7d8
        private void AnimateLevelUp(float addedProgress, int overallAddedLevels, int recentlyAddedLevels)
        {
            if (overallAddedLevels < 1)
            {
                UpdateProgressText();
            }
            else if (overallAddedLevels == recentlyAddedLevels || _container.UpLevelNotifyAnimation.Progress <= 0f)
            {
                _container.UpLevelNotifyAnimation.Play();
            }
            _container.UpLevelText.SetText("+" + overallAddedLevels);
            _container.OverflowSpriteFeelAnimation.Play(addedProgress, new global::System.ValueTuple<float, global::System.Action>(_container.AnimateLevelUpAt, () => OnAnimationPositionReached(overallAddedLevels)));
        }

        // PORTED_RVA: 0x506d9c4
        private void OnAnimationPositionReached(int overallAddedLevels)
        {
            if (overallAddedLevels < 1)
            {
                return;
            }
            _overallAddedLevels = 0;
            _container.UpLevelNotifyAnimation.StopAndReset();
            _container.UpLevelNotifyAnimation.ResetProgress();
            _container.CurrentLevelColorAnimation.Play();
            _container.CurrentLevelScaleAnimation.Play();
            UpdateProgressText();
        }

        // PORTED_RVA: 0x506d308
        private void UpdateProgressText()
        {
            int level = _experienceResource.RecountedLevelIndex;
            int prevExp = _experienceResource.GetExperienceAmount(level - 1);
            double curExp = _experienceResource.GetAmount();
            int nextExp = _experienceResource.GetExperienceAmount(level);
            _container.SetProgress(curExp - prevExp, nextExp - prevExp);
            string levelText = _viewDescription.LevelLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            _container.SetLevel(levelText);
        }
    }
}
