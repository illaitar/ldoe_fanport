// PORTED_CLASS: Client.UI.Common.QuestView.QuestViewController`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Client.UI.Common.StringFormatter;
using I2.Loc;

namespace Client.UI.Common.QuestView
{
    public class QuestViewController<TQuestView> : ShowHideBaseCoreController where TQuestView : IQuestView
    {
        protected readonly GameManager _manager;
        protected readonly IQuestInfo _questInfo;
        protected readonly TQuestView _questView;
        private readonly IStringFormatter _questNameFormatter;
        private readonly QuestsCollection _questsCollection;
        private readonly IRewardInfo _rewardInfo;

        // PORTED_RVA: 0x77e2534
        public QuestViewController(
            GameManager manager,
            TQuestView questView,
            IQuestInfo questInfo,
            IStringFormatter questNameFormatter,
            IRewardInfo rewardInfo)
        {
            _manager = manager;
            _questView = questView;
            _questInfo = questInfo;
            _questNameFormatter = questNameFormatter;
            _rewardInfo = rewardInfo;
            _questsCollection = _manager.Player.QuestsCollection;
        }

        // PORTED_RVA: 0x77e25f0
        protected override void OnActivate()
        {
            _questView.SetActive(true);
            DrawQuest();
            UpdateView();
        }

        // PORTED_RVA: 0x77e26c0
        private void Attach()
        {
            _questsCollection.QuestStarted += OnQuestStateChanged;
            _questsCollection.QuestCompleted += OnQuestStateChanged;
            _questsCollection.CancelEvent += OnQuestCancelled;
            _questsCollection.TaskStarted += OnTaskStateChanged;
            _questsCollection.TaskCompleted += OnTaskStateChanged;
            _questsCollection.TaskProgressChanged += OnTaskStateChanged;
        }

        // PORTED_RVA: 0x77e289c
        private void Detach()
        {
            _questsCollection.QuestStarted -= OnQuestStateChanged;
            _questsCollection.QuestCompleted -= OnQuestStateChanged;
            _questsCollection.CancelEvent -= OnQuestCancelled;
            _questsCollection.TaskStarted -= OnTaskStateChanged;
            _questsCollection.TaskCompleted -= OnTaskStateChanged;
            _questsCollection.TaskProgressChanged -= OnTaskStateChanged;
        }

        // PORTED_RVA: 0x77e2a78
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x77e2a88
        protected override void OnShow()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x77e2ac8
        protected override void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x77e2ad8
        private void DrawRewards()
        {
            _questView.DrawRewards(_manager, RewardInfoCalculator.GetInfo(_rewardInfo));
        }

        // PORTED_RVA: 0x77e2b9c
        private void OnQuestCancelled(IQuest quest)
        {
            if (quest.Id == _questInfo.Id)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x77e2c4c
        private void OnQuestStateChanged(string questId)
        {
            if (questId == _questInfo.Id)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x77e2d24
        private void OnTaskStateChanged(string questId, string taskId)
        {
            if (questId == _questInfo.Id)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x77e2dfc
        public virtual void UpdateView()
        {
            DrawQuest();
            DrawRewards();
            UpdateTasks();
            SetState();
        }

        // PORTED_RVA: 0x77e2e48
        protected virtual void DrawQuest()
        {
            string title = _questNameFormatter.Format(LocalizationManager.GetTermTranslation(_questInfo.Description.QuestName));
            string description = LocalizationManager.GetTermTranslation(_questInfo.Description.QuestDescriptionText);
            _questView.DrawQuest(title, description);
        }

        // PORTED_RVA: 0x77e31c0
        protected virtual void UpdateTasks()
        {
            if (_questView.IsDrawTaskList)
            {
                _questView.DrawTasks(_questInfo.GetActiveTasksInfo());
            }
            else
            {
                _questView.DrawActiveTask(_questInfo.GetPriorityTaskInfo());
            }
        }

        // PORTED_RVA: 0x77e33fc
        protected virtual void SetState()
        {
            if (_questInfo.IsCompleted)
            {
                _questView.SetState(2);
            }
            else if (_questInfo.InProgress)
            {
                _questView.SetState(1);
            }
            else
            {
                _questView.SetState(0);
            }
        }
    }
}
