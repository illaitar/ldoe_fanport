// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationExperienceAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Game.Dialogs.Seasons.BattlePass.LineRewardsPanel;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Either;
using Models.Unit;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationExperienceAnimationController : BaseCoreController
    {
        private readonly QuestsCollection _questsCollection;
        private readonly ReputationModel _model;
        private readonly IExperienceResource _experienceResource;
        private readonly ReputationDescription _description;
        private readonly RewardsScrollAnimationController _rewardsScrollAnimationController;
        private readonly List<RewardsGroupProgressAnimationController> _commonRewardProgressControllers;
        private readonly Dictionary<string, RewardsGroupProgressAnimationController> _specialRewardProgressControllers;
        private readonly Queue<int> _levelAnimationIndexesQueue = new Queue<int>();
        private IEither<Unit, RewardsGroupProgressAnimationController> _playingRewardProgressController;

        // PORTED_RVA: 0x4f4f644
        private bool IsPlaying => _playingRewardProgressController.IsRight && _playingRewardProgressController.AsRight.IsPlaying;

        // PORTED_RVA: 0x4f4f78c
        public ReputationExperienceAnimationController(
            GameManager manager,
            ReputationModel model,
            RewardsScrollAnimationController rewardsScrollAnimationController,
            IReadOnlyList<ReputationRewardCellsGroup> rewardCellGroups)
        {
            _questsCollection = manager.Player.QuestsCollection;
            _model = model;
            _experienceResource = model.ReputationLevelResource;
            _description = model.Description;
            _rewardsScrollAnimationController = rewardsScrollAnimationController;
            _commonRewardProgressControllers = BuildCommonRewardProgressControllers(rewardCellGroups);
            _specialRewardProgressControllers = BuildSpecialRewardProgressControllers(rewardCellGroups);
            _playingRewardProgressController = new Left<Unit, RewardsGroupProgressAnimationController>(Unit.unit);
        }

        // PORTED_RVA: 0x4f4f94c
        private List<RewardsGroupProgressAnimationController> BuildCommonRewardProgressControllers(IEnumerable<ReputationRewardCellsGroup> rewardCellGroups)
        {
            return BuildRewardProgressControllers(rewardCellGroups, rewardGroup => rewardGroup.GroupRewardInfo.RewardType != ReputationRewardViewType.Special).ToList();
        }

        // PORTED_RVA: 0x4f4fa58
        private Dictionary<string, RewardsGroupProgressAnimationController> BuildSpecialRewardProgressControllers(IEnumerable<ReputationRewardCellsGroup> rewardCellGroups)
        {
            return BuildRewardProgressControllers(rewardCellGroups, rewardGroup => rewardGroup.GroupRewardInfo.RewardType == ReputationRewardViewType.Special)
                .ToDictionary(controller => _description.SpecialRewards[controller.GroupRewardInfo.LevelIndex].Quest);
        }

        // PORTED_RVA: 0x4f4fbc0
        private IEnumerable<RewardsGroupProgressAnimationController> BuildRewardProgressControllers(
            IEnumerable<ReputationRewardCellsGroup> rewardCellsGroups,
            Func<ReputationRewardCellsGroup, bool> predicate)
        {
            return rewardCellsGroups
                .Where(predicate)
                .OrderBy(rewardGroup => rewardGroup.GroupRewardInfo.LevelIndex)
                .Select(CreateRewardProgressController);
        }

        // PORTED_RVA: 0x4f4fd70
        private RewardsGroupProgressAnimationController CreateRewardProgressController(ReputationRewardCellsGroup rewardGroup)
        {
            return new RewardsGroupProgressAnimationController(_rewardsScrollAnimationController, rewardGroup.RewardProgressAnimationContainer, rewardGroup);
        }

        // PORTED_RVA: 0x4f4ff04
        protected override void OnActivate()
        {
            InitRewardProgressControllers();
            TryResetSavedExperienceProgress();
            UpdateExperienceProgress();
            Attach();
        }

        // PORTED_RVA: 0x4f4ff2c
        private void InitRewardProgressControllers()
        {
            foreach (RewardsGroupProgressAnimationController controller in _commonRewardProgressControllers.Concat(_specialRewardProgressControllers.Values))
            {
                controller.Activate();
            }
        }

        // PORTED_RVA: 0x4f505b4
        private void DisposeRewardProgressControllers()
        {
            foreach (RewardsGroupProgressAnimationController controller in _commonRewardProgressControllers.Concat(_specialRewardProgressControllers.Values))
            {
                controller.Deactivate();
            }
            _commonRewardProgressControllers.Clear();
            _specialRewardProgressControllers.Clear();
        }

        // PORTED_RVA: 0x4f50464
        private void Attach()
        {
            _experienceResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
            _questsCollection.QuestCompleted += OnQuestCompleted;
        }

        // PORTED_RVA: 0x4f50908
        private void Detach()
        {
            _experienceResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            _questsCollection.QuestCompleted -= OnQuestCompleted;
        }

        // PORTED_RVA: 0x4f50a58
        private void OnExperienceAmountChanged(double _1, double _2, double _3)
        {
            UpdateExperienceProgress();
        }

        // PORTED_RVA: 0x4f50a5c
        private void OnQuestCompleted(string _)
        {
            UpdateExperienceProgress();
        }

        // PORTED_RVA: 0x4f50368
        private void UpdateExperienceProgress()
        {
            int lastSavedExperience = LdoePlayerPrefs.GetInt(_description.ReputationExperienceKey, 0);
            int currentExperience = _model.GetCurrentExperience();
            StopExperienceProgressAnimation();
            if (currentExperience < lastSavedExperience)
            {
                ResetRewardProgressInstantly();
                SetExperienceProgressInstantly(currentExperience);
            }
            else if (currentExperience == lastSavedExperience)
            {
                SetExperienceProgressInstantly(lastSavedExperience);
            }
            else
            {
                PlayExperienceProgressAnimation(lastSavedExperience, currentExperience);
            }
            LdoePlayerPrefs.SetInt(_description.ReputationExperienceKey, currentExperience);
        }

        // PORTED_RVA: 0x4f50e10
        private void ResetRewardProgressInstantly()
        {
            foreach (RewardsGroupProgressAnimationController controller in _commonRewardProgressControllers)
            {
                controller.SetProgressInstantly(0f);
            }
            foreach (RewardsGroupProgressAnimationController controller in _specialRewardProgressControllers.Values)
            {
                controller.SetProgressInstantly(0f);
            }
        }

        // PORTED_RVA: 0x4f5021c
        private void TryResetSavedExperienceProgress()
        {
            int lastSavedExperience = LdoePlayerPrefs.GetInt(_description.ReputationExperienceKey, 0);
            int currentExperience = (int)_experienceResource.GetAmount();
            if (lastSavedExperience > currentExperience)
            {
                LdoePlayerPrefs.SetInt(_description.ReputationExperienceKey, 0);
            }
        }

        // PORTED_RVA: 0x4f5122c
        private void PlayExperienceProgressAnimation(int lastSavedExperience, int currentExperience)
        {
            _rewardsScrollAnimationController.SetExperienceAnimationPriority();
            int lastSavedLevelIndex = ClampLevelIndex(_experienceResource.GetLevelIndex(lastSavedExperience));
            int currentLevelIndex = ClampLevelIndex(_experienceResource.GetLevelIndex(currentExperience));
            ScheduleLevelAnimationsForIndexesInterval(lastSavedLevelIndex, currentLevelIndex);
            if (IsPlaying)
            {
                return;
            }
            SetFullExperienceProgressUntilLevel(lastSavedLevelIndex);
            StartAnimation(lastSavedLevelIndex + _model.FreeLevel.Item1, (currentLevelIndex, currentExperience), (lastSavedLevelIndex, lastSavedExperience));
            _rewardsScrollAnimationController.SetRewardViewPosition(_commonRewardProgressControllers[Math.Min(lastSavedLevelIndex, _commonRewardProgressControllers.Count - 1)]);
        }

        // PORTED_RVA: 0x4f50c4c
        private void StopExperienceProgressAnimation()
        {
            if (!IsPlaying)
            {
                return;
            }
            _levelAnimationIndexesQueue.Clear();
            foreach (RewardsGroupProgressAnimationController controller in _commonRewardProgressControllers)
            {
                controller.StopAnimation();
            }
            _playingRewardProgressController = new Left<Unit, RewardsGroupProgressAnimationController>(Unit.unit);
        }

        // PORTED_RVA: 0x4f515ac
        private void ScheduleLevelAnimationsForIndexesInterval(int lastSavedLevelIndex, int currentLevelIndex)
        {
            for (int i = lastSavedLevelIndex + 1; i <= currentLevelIndex; i++)
            {
                _levelAnimationIndexesQueue.Enqueue(i);
            }
        }

        // PORTED_RVA: 0x4f518e4
        private void StartAnimation(int targetLevelIndex, (int, int) currentLevel, (int, int)? lastSavedLevel = null)
        {
            int lastIndex = _commonRewardProgressControllers.Count - 1;
            if (!IsAnimationLoopAvailable() && targetLevelIndex > lastIndex)
            {
                return;
            }
            RewardsGroupProgressAnimationController targetController = _commonRewardProgressControllers[Math.Min(targetLevelIndex, lastIndex)];
            bool isLastLevel = currentLevel.Item1 <= targetLevelIndex - _model.FreeLevel.Item1;
            float endProgress = GetExperienceProgress(currentLevel.Item1, currentLevel.Item2);
            float fromProgress = lastSavedLevel.HasValue ? GetExperienceProgress(lastSavedLevel.Value.Item1, lastSavedLevel.Value.Item2) : 0f;
            float toProgress = isLastLevel ? endProgress : 1f;
            float duration = (toProgress - fromProgress) * _description.ExperienceAnimationDuration;
            if (duration <= 0.0001f)
            {
                duration = 0.0001f;
            }
            if (!isLastLevel && targetLevelIndex > 0)
            {
                RewardsGroupProgressAnimationController destController = _commonRewardProgressControllers[Math.Min(targetLevelIndex + _model.FreeLevel.Item2, lastIndex)];
                RewardsGroupProgressAnimationController srcController = _commonRewardProgressControllers[Math.Min(targetLevelIndex - _model.FreeLevel.Item1, lastIndex)];
                int srcPos = GetEndRewardViewPosition(srcController);
                int destPos = GetEndRewardViewPosition(destController);
                _rewardsScrollAnimationController.StartExperienceAnimation(srcPos, destPos, duration);
            }
            targetController.PlayAnimation(fromProgress, toProgress, duration, () =>
            {
                if (!isLastLevel)
                {
                    SetFullExperienceProgressUntilLevel(targetLevelIndex);
                }
                AnimateScheduledLevels(currentLevel);
            });
            _playingRewardProgressController = new Right<Unit, RewardsGroupProgressAnimationController>(targetController);
        }

        // PORTED_RVA: 0x4f51c3c
        private bool IsAnimationLoopAvailable()
        {
            return _commonRewardProgressControllers.Last().GroupRewardInfo.RewardType == ReputationRewardViewType.Infinite;
        }

        // PORTED_RVA: 0x4f51da8
        private static int GetEndRewardViewPosition(IRewardViewInfo rewardViewInfo)
        {
            return rewardViewInfo.RewardPosition + rewardViewInfo.RewardWidth / 2;
        }

        // PORTED_RVA: 0x4f51fc0
        private void AnimateScheduledLevels((int, int) currentLevel)
        {
            while (_levelAnimationIndexesQueue.Count > 0)
            {
                int index = _levelAnimationIndexesQueue.Dequeue();
                if (index <= _commonRewardProgressControllers.Count)
                {
                    StartAnimation(index + _model.FreeLevel.Item1, currentLevel);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4f5162c
        private void SetFullExperienceProgressUntilLevel(int lastFullProgressRewardLevelIndex)
        {
            bool loopAvailable = IsAnimationLoopAvailable();
            int lastCommonIndex = _commonRewardProgressControllers.Count - 1;
            int maxIndex = Math.Min(lastFullProgressRewardLevelIndex, lastCommonIndex);
            for (int i = 0; i <= maxIndex; i++)
            {
                if (!_model.IsRewardLimited(ReputationRewardType.Regular, i) && !(i == lastCommonIndex && loopAvailable))
                {
                    _commonRewardProgressControllers[i].SetProgressInstantly(1f);
                }
            }
            foreach ((string questId, RewardsGroupProgressAnimationController controller) in _specialRewardProgressControllers)
            {
                int levelIndex = controller.GroupRewardInfo.LevelIndex;
                bool hasLimited = _model.TryGetFirstLimitedRewardLevelIndex(out int limitedLevelIndex);
                if ((!hasLimited || levelIndex <= limitedLevelIndex) && IsQuestCompleted(questId))
                {
                    controller.SetProgressInstantly(1f);
                }
            }
        }

        // PORTED_RVA: 0x4f51070
        private void SetExperienceProgressInstantly(double experience)
        {
            _rewardsScrollAnimationController.StopAnimation();
            int levelIndex = ClampLevelIndex(_experienceResource.GetLevelIndex(experience));
            (bool passed, int lastPassedLevel) = _model.GetLastPassedLevel();
            if (passed)
            {
                SetFullExperienceProgressUntilLevel(lastPassedLevel);
            }
            int lastIndex = _commonRewardProgressControllers.Count - 1;
            if (levelIndex <= lastIndex || IsAnimationLoopAvailable())
            {
                float progress = GetExperienceProgress(levelIndex, experience);
                RewardsGroupProgressAnimationController controller = _commonRewardProgressControllers[Math.Min(levelIndex + _model.FreeLevel.Item1, lastIndex)];
                controller.SetProgressInstantly(progress);
            }
            _rewardsScrollAnimationController.SetRewardViewPosition(_commonRewardProgressControllers[Math.Min(levelIndex, lastIndex)]);
        }

        // PORTED_RVA: 0x4f51ca4
        private float GetExperienceProgress(int levelIndex, double experience)
        {
            return _experienceResource.GetExperienceProgressToNextLevel(levelIndex, experience).Item4;
        }

        // PORTED_RVA: 0x4f514f0
        private int ClampLevelIndex(int levelIndex)
        {
            return levelIndex < 0 ? _experienceResource.MaxLevelIndex : levelIndex;
        }

        // PORTED_RVA: 0x4f5215c
        private bool IsQuestCompleted(string questId)
        {
            return _questsCollection.IsQuestComplete(questId);
        }

        // PORTED_RVA: 0x4f522a0
        protected override void OnDeactivate()
        {
            Detach();
            StopExperienceProgressAnimation();
            DisposeRewardProgressControllers();
        }
    }
}
