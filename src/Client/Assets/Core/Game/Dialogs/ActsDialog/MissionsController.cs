// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.MissionsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class MissionsController : ControllerBase
    {
        [SerializeField]
        private MissionsContainer _container;
        private GameManager _manager;
        private IActDescription _actDescription;
        private ChapterDescription _chapterDescription;
        private IRequirement _premiumUnlockRequirement;
        private MissionDescription _currentMission;
        private ActsPanelModel _model;
        private string _missionTerm;

        // PORTED_RVA: 0x52dcdac
        // PORTED_RVA: 0x52dce48
        public event Action MissionUpdate;

        // PORTED_RVA: 0x52dc630
        public void Init(GameManager manager)
        {
            _manager = manager;
            _model = _manager.Player.ActsAndBunkers.ActModel;
            Attach();
        }

        // PORTED_RVA: 0x52dc92c
        public void Show(IActDescription actDescription, ChapterDescription description)
        {
            _actDescription = actDescription;
            _chapterDescription = description;
            _premiumUnlockRequirement = actDescription.PremiumUnlockRequirement;
            _missionTerm = actDescription.MissionTerm;
            _currentMission = GetOpenMission();
            if (_currentMission != null)
            {
                _manager.AnalyticsManager.CustomTrack(true, true, "acts", "switch", _currentMission.Id);
            }

            UpdateView();
        }

        // PORTED_RVA: 0x52df038
        private bool ResetQuest()
        {
            if (!QuestExist())
            {
                return false;
            }

            _manager.Player.QuestsCollection.CancelQuest(_currentMission.QuestId);
            if (!_manager.Player.QuestsCollection.StartNewQuest(_currentMission.QuestId))
            {
                return false;
            }

            UpdateView();
            return true;
        }

        // PORTED_RVA: 0x52df0cc
        private bool QuestExist()
        {
            return _currentMission != null && _manager.Player.QuestsCollection.ActiveQuests.ContainsKey(_currentMission.QuestId);
        }

        // PORTED_RVA: 0x52df120
        private void OnTabClicked(MissionDescription mission)
        {
            if (_currentMission == mission)
            {
                return;
            }

            if (!mission.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }

            _currentMission = mission;
            _manager.AnalyticsManager.CustomTrack(true, true, "acts", "switch", _currentMission.Id);
            UpdateView();
        }

        // PORTED_RVA: 0x52df2d8
        private void OnPremiumButtonClicked()
        {
            ActsBuyPremiumDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ActsBuyPremiumDialog>("acts_buy_premium_dialog");
            dialog.Setup(_actDescription, OnPremiumBuySucceed);
            dialog.Show();
            _manager.AnalyticsManager.CustomTrack(true, true, "acts", "premium", "open");
        }

        // PORTED_RVA: 0x52df460
        private void OnClaimButtonClicked()
        {
            if (!CheckClaim())
            {
                return;
            }

            bool premiumUnlocked = _premiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool premiumRewardTaken = _currentMission.PremiumRewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            if (!_currentMission.RewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _currentMission.Reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            if (premiumUnlocked && !premiumRewardTaken)
            {
                _currentMission.PremiumReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            _model.CallModelUpdate();
            UpdateView();
            MissionUpdate?.Invoke();
        }

        // PORTED_RVA: 0x52dfc18
        private void OnPremiumBuySucceed()
        {
            UpdateView();
            MissionUpdate?.Invoke();
        }

        // PORTED_RVA: 0x52deff4
        private void UpdateView()
        {
            if (!QuestExist())
            {
                return;
            }

            DrawTabs();
            DrawText();
            DrawRewards();
            DrawQuests();
            DrawButtons();
        }

        // PORTED_RVA: 0x52dfc54
        private void DrawTabs()
        {
            int count = Math.Min(_container.Tabs.Count, _chapterDescription.Missions.Count);
            for (int i = 0; i < count; i++)
            {
                MissionDescription mission = _chapterDescription.Missions[i];
                bool isCurrent = mission == _currentMission;
                int state = isCurrent ? 1 : 0;
                if (!mission.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    state = 2;
                }

                bool notify = CheckMissionNotify(mission);
                string missionText = string.Format(LocalizationManager.GetTermTranslation(_missionTerm, true), i + 1);
                _container.Tabs[i].Show(i + 1, missionText, isCurrent, mission, state, notify);
            }

            for (int i = count; i < _container.Tabs.Count; i++)
            {
                _container.Tabs[i].Hide();
            }

            LayoutRebuilder.MarkLayoutForRebuild(_container.TabsRectTransform);
        }

        // PORTED_RVA: 0x52e0d3c
        private bool CheckMissionNotify(MissionDescription mission)
        {
            if (!_manager.Player.QuestsCollection.ActiveQuests.ContainsKey(mission.QuestId))
            {
                return false;
            }

            if (_manager.Player.QuestsCollection.ActiveQuests[mission.QuestId].State != QuestNodeState.Completed)
            {
                return false;
            }

            return _model.GetAvailableRewardsCountForMission(mission, _actDescription) > 0;
        }

        // PORTED_RVA: 0x52dffa8
        private void DrawText()
        {
            _container.Title.Term = _currentMission.TitleTerm;
            _container.Description.SetTerm(_currentMission.DescriptionTerm);
        }

        // PORTED_RVA: 0x52e0000
        private void DrawRewards()
        {
            foreach (ActsDialogRewardCell rewardCell in _container.Rewards)
            {
                rewardCell.Hide();
            }

            IRewardInfo freeRewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_currentMission.PreviewReward.Type, new object[] { _manager, _currentMission.PreviewReward });
            List<SingleRewardInfo> freeInfos = global::RewardInfoCalculator.GetInfo(freeRewardInfo, false).ToList();

            IRewardInfo premiumRewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_currentMission.PremiumPreviewReward.Type, new object[] { _manager, _currentMission.PremiumPreviewReward });
            List<SingleRewardInfo> premiumInfos = global::RewardInfoCalculator.GetInfo(premiumRewardInfo, false).ToList();

            int totalCount = freeInfos.Count + premiumInfos.Count;
            if (totalCount < 1)
            {
                return;
            }

            for (int i = 0; i < totalCount; i++)
            {
                if (i >= _container.Rewards.Count)
                {
                    return;
                }

                SingleRewardInfo info = i < freeInfos.Count ? freeInfos[i] : premiumInfos[i - freeInfos.Count];
                _container.Rewards[i].Init(_manager, info);
                _container.Rewards[i].Draw();
                _container.Rewards[i].SetStatusState(GetRewardState(i >= freeInfos.Count));
            }
        }

        // PORTED_RVA: 0x52e0f74
        private int GetRewardState(bool isPremiumReward)
        {
            bool premiumUnlocked = _premiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool taken = isPremiumReward
                ? _currentMission.PremiumRewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                : _currentMission.RewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            if (taken)
            {
                return 1;
            }

            if (!isPremiumReward)
            {
                return 0;
            }

            return premiumUnlocked ? 3 : 2;
        }

        // PORTED_RVA: 0x52e05e0
        private void DrawQuests()
        {
            IQuest quest = _manager.Player.QuestsCollection.ActiveQuests[_currentMission.QuestId];
            int totalTasks = CalcCountTasks(quest);
            int completedTasks = CalcCountCompletedTasks(quest);

            List<Image> progressImages = _container.GetActiveProgressImages(totalTasks);
            for (int i = 0; i < progressImages.Count; i++)
            {
                progressImages[i].enabled = i < completedTasks;
            }

            string progressTerm = LocalizationManager.GetTermTranslation(_container.MissionProgressTerm, true);
            _container.MissionProgressText.text = string.Format("{0} {1}/{2}", progressTerm, completedTasks, totalTasks);

            if (completedTasks < totalTasks)
            {
                _container.MissionState.State = 0;
                ITask priorityTask = GetPriorityTask(quest);
                if (priorityTask == null)
                {
                    return;
                }

                _container.TaskDescription.text = LocalizationManager.GetTermTranslation(priorityTask.Description.Title, true);
                _container.TaskProgressText.text = string.Format("{0}/{1}", priorityTask.TaskCounter, priorityTask.Description.CompleteAmount.GetValue());
            }
            else
            {
                _container.MissionState.State = 1;
            }
        }

        // PORTED_RVA: 0x52e11b4
        private int CalcCountTasks(IQuest quest)
        {
            return _currentMission.AreAllTasksVisible ? quest.Tasks.Count : _currentMission.VisibleTasks.Count;
        }

        // PORTED_RVA: 0x52e1300
        private int CalcCountCompletedTasks(IQuest quest)
        {
            if (_currentMission.AreAllTasksVisible)
            {
                return quest.Tasks.Count(task => task.Value.State == TaskState.Completed);
            }

            return quest.Tasks.Count(task => task.Value.State == TaskState.Completed && _currentMission.VisibleTasks.Contains(task.Key));
        }

        // PORTED_RVA: 0x52e1540
        private ITask GetPriorityTask(IQuest quest)
        {
            List<ITask> activeTasks = _currentMission.AreAllTasksVisible
                ? quest.GetActiveTasks().ToList()
                : quest.GetActiveTasks().Where(task => _currentMission.VisibleTasks.Contains(task.Description.Id)).ToList();
            if (activeTasks.Count == 0)
            {
                return quest.Tasks.FirstOrDefault().Value;
            }

            ITask priorityTask = activeTasks[0];
            for (int i = 1; i < activeTasks.Count; i++)
            {
                if (activeTasks[i].Description.SortOrder < priorityTask.Description.SortOrder)
                {
                    priorityTask = activeTasks[i];
                }
            }

            return priorityTask;
        }

        // PORTED_RVA: 0x52e0bac
        private void DrawButtons()
        {
            _container.ClaimButton.interactable = CheckClaim();
            bool premiumUnlocked = _premiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.PremiumButton.interactable = !premiumUnlocked;
            _container.PremiumButton.gameObject.SetSafeActive(!premiumUnlocked);
            _container.ResetMissionButton.gameObject.SetSafeActive(GetResetButtonState());
        }

        // PORTED_RVA: 0x52e19dc
        private bool GetResetButtonState()
        {
            return QuestExist() && _currentMission.ResetQuestButtonVisibilityRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x52df890
        private bool CheckClaim()
        {
            if (_currentMission == null)
            {
                return false;
            }

            bool premiumUnlocked = _premiumUnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool premiumTaken = _currentMission.PremiumRewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            bool rewardTaken = _currentMission.RewardWasTakenRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            if ((premiumTaken || !premiumUnlocked) && rewardTaken)
            {
                return false;
            }

            return _manager.Player.QuestsCollection.ActiveQuests[_currentMission.QuestId].State == QuestNodeState.Completed;
        }

        // PORTED_RVA: 0x52dee6c
        private MissionDescription GetOpenMission()
        {
            if (_chapterDescription == null)
            {
                return null;
            }

            for (int i = _chapterDescription.Missions.Count - 1; i >= 0; i--)
            {
                MissionDescription mission = _chapterDescription.Missions[i];
                if (mission.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    return mission;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x52deba8
        private void Attach()
        {
            foreach (MissionTab tab in _container.Tabs)
            {
                tab.Clicked += OnTabClicked;
            }

            _container.ClaimButton.onClick.AddListener(OnClaimButtonClicked);
            _container.PremiumButton.onClick.AddListener(OnPremiumButtonClicked);
            _container.ResetMissionButton.onClick.AddListener(OnResetButtonClick);
        }

        // PORTED_RVA: 0x52e1ae0
        private void Detach()
        {
            foreach (MissionTab tab in _container.Tabs)
            {
                tab.Clicked -= OnTabClicked;
            }

            _container.ClaimButton.onClick.RemoveListener(OnClaimButtonClicked);
            _container.PremiumButton.onClick.RemoveListener(OnPremiumButtonClicked);
            _container.ResetMissionButton.onClick.RemoveListener(OnResetButtonClick);
        }

        // PORTED_RVA: 0x52e1da4
        private void OnResetButtonClick()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup("act_reset_mission_dialog");
            dialog.AddOnConfirm(result =>
            {
                if (result && ResetQuest())
                {
                    _currentMission.ResetQuestReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                }
            });
            dialog.Show();
        }

        // PORTED_RVA: 0x52e1eb4
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x52dcc88
        public void TurnOffButtons()
        {
            _container.ClaimButton.interactable = false;
            _container.PremiumButton.interactable = false;
        }

        // PORTED_RVA: 0x52e1eb8
        public MissionsController()
        {
        }
    }
}
