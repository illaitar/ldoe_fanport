// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisProgressInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Game.Dialogs.GenesisReputation.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisProgressInfoController : ControllerBase
    {
        [SerializeField]
        private GenesisProgressInfoContainer _container;
        private GameManager _manager;
        private GenesisTabDescription _description;
        private IExperienceResource _experience;
        private int _recountedLevel;
        private int _currentLevelIndex;

        // PORTED_RVA: 0x517483c
        private bool ThereIsNotTakenReward => _currentLevelIndex < _recountedLevel;

        // PORTED_RVA: 0x5171348
        public void Init(GameManager manager)
        {
            _manager = manager;
            _container.RewardController.Init(_manager.ModelView.TooltipModelView);
        }

        // PORTED_RVA: 0x5172498
        public void VisualizeDescription(GenesisTabDescription description, bool animate)
        {
            UpdateData(description);
            UpdateView(animate);
        }

        // PORTED_RVA: 0x5174140
        private void UpdateData(GenesisTabDescription description)
        {
            if (_description != description)
            {
                _description = description;
                _experience = _manager.Player.Get<IResourceCollection>("resources").Get<IExperienceResource>(_description.ExperienceId);
            }

            _currentLevelIndex = _experience.CurrentLevelIndex;
            _recountedLevel = _experience.RecountedLevelIndex;
        }

        // PORTED_RVA: 0x5174374
        private void UpdateView(bool animate)
        {
            StopAnimation();
            DrawProgressBar(animate);
            DrawNextReward(animate);
            DrawNextRewardTerm();
            if (!animate)
            {
                DrawProgressDescription(GetLevelProgressInPercent());
            }
        }

        // PORTED_RVA: 0x5174510
        private void DrawNextRewardTerm()
        {
            _container.NextRewardLocalize.SetTerm(IsLastLevel() ? _description.AllRewardsReceivedTerm : _description.NextRewardTerm);
        }

        // PORTED_RVA: 0x51743f8
        private void DrawProgressBar(bool animate = false)
        {
            float progressFillAmount = _recountedLevel > _currentLevelIndex ? 1f : GetLevelProgress();
            if (animate)
            {
                AnimateProgress(progressFillAmount);
            }
            else
            {
                _container.Progress.fillAmount = progressFillAmount;
            }
        }

        // PORTED_RVA: 0x51743d4
        private void StopAnimation()
        {
            _container.ProgressBarAnimation.Stop();
        }

        // PORTED_RVA: 0x5174a00
        private void AnimateProgress(float progressFillAmount)
        {
            _container.ProgressBarAnimation.From = 0f;
            _container.ProgressBarAnimation.To = progressFillAmount;
            _container.ProgressBarAnimation.AddOnFinish(_ => UpdateView(false));
            _container.ProgressBarAnimation.AddOnProcess(() => DrawProgressDescription(Mathf.RoundToInt(_container.Progress.fillAmount * 100f)));
            _container.ProgressBarAnimation.Play();
        }

        // PORTED_RVA: 0x5174458
        private void DrawNextReward(bool animate = false)
        {
            CommonRewardDescription rewardDescription = GetCommonRewardDescription();
            Sprite sprite = _manager.LoadManager.GetSprite(rewardDescription.RewardSpritePath);
            _container.RewardController.SetReward(sprite, rewardDescription.RewardToolTipCaption, rewardDescription.RewardToolTipDescription);
            if (IsLastLevel())
            {
                _container.RewardState.State = 2;
            }
            else
            {
                _container.RewardState.State = !animate && ThereIsNotTakenReward ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x5174668
        private void DrawProgressDescription(int progressInPercent)
        {
            string achieved = LocalizationManager.GetTermTranslation("sync_ui_quest_terminal_label_achived", true);
            _container.LevelProgressInPercent.text = string.Format("{0}% {1}", progressInPercent, achieved);
        }

        // PORTED_RVA: 0x5174568
        private int GetLevelProgressInPercent()
        {
            if (_recountedLevel > _currentLevelIndex)
            {
                return 100;
            }

            return Mathf.RoundToInt(GetLevelProgress() * 100f);
        }

        // PORTED_RVA: 0x517484c
        private float GetLevelProgress()
        {
            int prevExp = _experience.GetExperienceAmount(_recountedLevel - 1);
            double currentExp = _experience.GetAmount();
            int nextExp = _experience.GetExperienceAmount(_recountedLevel);
            return (float)(currentExp - prevExp) / (nextExp - prevExp);
        }

        // PORTED_RVA: 0x5174b2c
        private CommonRewardDescription GetCommonRewardDescription()
        {
            if (!IsLastLevel())
            {
                if (_currentLevelIndex < _experience.Levels.Count - 1)
                {
                    return _description.CommonRewards[_currentLevelIndex];
                }

                return _description.CommonRewardForInfinityLevels;
            }

            return _description.CommonRewards[_description.CommonRewards.Count - 1];
        }

        // PORTED_RVA: 0x5174774
        private bool IsLastLevel()
        {
            return _experience.IsMaxLevel && _description.HasLimitedLevels;
        }

        // PORTED_RVA: 0x5174e34
        public override void Dispose()
        {
            StopAnimation();
            _container.RewardController.Dispose();
        }

        // PORTED_RVA: 0x5174e64
        public GenesisProgressInfoController()
        {
        }
    }
}
