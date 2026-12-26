// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationQuestPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationQuestPanelController : BaseCoreController
    {
        private readonly Player _player;
        private readonly ReputationModel _model;
        private readonly ReputationDescription _description;
        private readonly ReputationDialogContainer _container;
        private readonly IExperienceResource _experienceResource;

        // PORTED_RVA: 0x4f55668
        public ReputationQuestPanelController(
            Player player,
            ReputationModel model,
            ReputationDescription description,
            ReputationDialogContainer container,
            IExperienceResource resource)
        {
            _player = player;
            _model = model;
            _description = description;
            _container = container;
            _experienceResource = resource;
        }

        // PORTED_RVA: 0x4f5ffc4
        protected override void OnActivate()
        {
            UpdateQuestPanel();
            Attach();
        }

        // PORTED_RVA: 0x4f60128
        private void Attach()
        {
            _experienceResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
            _player.QuestsCollection.QuestCompleted += OnQuestCompleted;
            _player.QuestsCollection.TaskProgressChanged += OnTaskProgressChanged;
        }

        // PORTED_RVA: 0x4f602e4
        private void Detach()
        {
            _experienceResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
            _player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
            _player.QuestsCollection.TaskProgressChanged -= OnTaskProgressChanged;
        }

        // PORTED_RVA: 0x4f604a0
        private void OnExperienceAmountChanged(double _1, double _2, double _3)
        {
            UpdateQuestPanel();
        }

        // PORTED_RVA: 0x4f604a4
        private void OnQuestCompleted(string _)
        {
            UpdateQuestPanel();
        }

        // PORTED_RVA: 0x4f604a8
        private void OnTaskProgressChanged(string questId, string _)
        {
            if (TryGetInProgressQuest(out ReputationSpecialRewardDescription specialRewardDescription) && specialRewardDescription.Quest == questId)
            {
                UpdateQuestPanel();
            }
        }

        // PORTED_RVA: 0x4f5ffdc
        private void UpdateQuestPanel()
        {
            if (!_model.TryGetFirstLimitedRewardLevelIndex(out _))
            {
                string commentTerm = _description.RegularCommentLabel.GetLabel(_player, _player.Context.Arguments);
                _container.SetQuestLockState(commentTerm, null);
                return;
            }
            if (TryGetInProgressQuest(out ReputationSpecialRewardDescription specialRewardDescription))
            {
                SetQuestPanelWithInProgressQuest(specialRewardDescription);
            }
            else
            {
                SetQuestPanelWithoutInProgressQuest();
            }
        }

        // PORTED_RVA: 0x4f604fc
        private bool TryGetInProgressQuest(out ReputationSpecialRewardDescription specialRewardDescription)
        {
            specialRewardDescription = _description.SpecialRewards.FirstOrDefault(pair =>
            {
                (bool available, QuestNodeState state) = _model.IsSpecialRewardAvailable(pair.Key);
                return available && state == QuestNodeState.InProcess;
            }).Value;
            return specialRewardDescription != null;
        }

        // PORTED_RVA: 0x4f605d0
        private void SetQuestPanelWithInProgressQuest(ReputationSpecialRewardDescription specialRewardDescription)
        {
            IQuestInfo questInfo = _player.QuestsCollection.GetQuestInfo(specialRewardDescription.Quest);
            if (!questInfo.GetActiveTasksInfo().Any())
            {
                return;
            }
            ITaskInfo taskInfo = questInfo.GetPriorityActiveTaskInfo();
            int completeAmount = taskInfo.Description.CompleteAmount.GetValue();
            string commentTerm = specialRewardDescription.CommentTerm.GetLabel(_player, _player.Context.Arguments);
            string taskTipTerm = taskInfo.Description.Title;
            SetupContents(true, commentTerm, taskTipTerm, (taskInfo.TaskCounter, completeAmount));
        }

        // PORTED_RVA: 0x4f60a68
        private void SetQuestPanelWithoutInProgressQuest()
        {
            string commentTerm = _description.RegularCommentLabel.GetLabel(_player, _player.Context.Arguments);
            string taskTipTerm = _description.NotEnoughReputationLabel.GetLabel(_player, _player.Context.Arguments);
            SetupContents(false, commentTerm, taskTipTerm, null);
        }

        // PORTED_RVA: 0x4f60bf0
        private void SetupContents(bool isQuestInProgress, string questCommentTerm, string questTaskTipTerm, (int, int)? taskCount)
        {
            _container.SetQuestLockState(questCommentTerm, isQuestInProgress);
            _container.SetQuestTaskTip(questTaskTipTerm, isQuestInProgress);
            _container.SetTaskCount(taskCount);
        }

        // PORTED_RVA: 0x4f60cb4
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
