// PORTED_CLASS: Assets.Core.Models.Analytics.AnalyticTutorialController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using DevToDev.Analytics;
using Extensions;

namespace Assets.Core.Models.Analytics
{
    public class AnalyticTutorialController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly QuestsCollection _questsCollection;
        private readonly List<string> _tutorialQuests;
        private const int _startCode = -1;
        private const int _finishCode = -2;
        private const int _errorCode = -3;

        // PORTED_RVA: 0x5f45c28
        public AnalyticTutorialController(GameManager manager)
        {
            _manager = manager;
            _questsCollection = _manager.Player.QuestsCollection;
            _tutorialQuests = _manager.References.Analytics.AnalyticsCategories.CategoriesQuests["trophy_road"];
        }

        // PORTED_RVA: 0x5f45d10
        public static bool CheckNeedCreateController(GameManager manager)
        {
            string lastQuest = manager.References.Analytics.AnalyticsCategories.CategoriesQuests["trophy_road"].LastOrDefault();
            if (lastQuest == null)
            {
                return false;
            }
            if (!manager.Player.QuestsCollection.ActiveQuests.TryGetValue(lastQuest, out IQuest quest))
            {
                return true;
            }
            return quest.State != QuestNodeState.Completed;
        }

        // PORTED_RVA: 0x5f45eec
        public static int CalcStepIndex(GameManager manager, List<string> tutorialQuests, string questId, string taskId)
        {
            // PORTED_RVA: 0x5f45ffc
            int CalcPreviewQuestsTasksCount()
            {
                int count = 0;
                for (int i = 0; i < tutorialQuests.Count && tutorialQuests[i] != questId; i++)
                {
                    count += manager.References.Quests[tutorialQuests[i]].Tasks.Count;
                }
                return count;
            }

            // PORTED_RVA: 0x5f4617c
            bool CalcIndexCurrentTaskRecursive(IDictionary<string, object> tasksOrderNode, ref int counter)
            {
                if (tasksOrderNode == null)
                {
                    return false;
                }
                if (tasksOrderNode.GetString("type", string.Empty) == "single")
                {
                    counter++;
                    return tasksOrderNode.GetString("task", string.Empty) == taskId;
                }
                IList<IDictionary<string, object>> nodes = tasksOrderNode.GetNodeList("nodes");
                if (nodes != null)
                {
                    foreach (IDictionary<string, object> node in nodes)
                    {
                        if (CalcIndexCurrentTaskRecursive(node, ref counter))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }

            int previewCount = CalcPreviewQuestsTasksCount();
            int counter = 0;
            if (!CalcIndexCurrentTaskRecursive(manager.References.Quests[questId].TasksOrder, ref counter))
            {
                return _errorCode;
            }
            return previewCount + counter;
        }

        // PORTED_RVA: 0x5f4651c
        protected override void OnActivate()
        {
            _questsCollection.QuestStarted += OnQuestStarted;
            _questsCollection.QuestCompleted += OnQuestCompleted;
            _questsCollection.TaskCompleted += OnTaskCompleted;
        }

        // PORTED_RVA: 0x5f46650
        protected override void OnDeactivate()
        {
            _questsCollection.QuestStarted -= OnQuestStarted;
            _questsCollection.QuestCompleted -= OnQuestCompleted;
            _questsCollection.TaskCompleted -= OnTaskCompleted;
        }

        // PORTED_RVA: 0x5f46784
        private void OnQuestStarted(string questId)
        {
            if (questId == _tutorialQuests[0])
            {
                SendTutorialStartedAnalytic();
            }
        }

        // PORTED_RVA: 0x5f46814
        private void OnQuestCompleted(string questId)
        {
            if (questId == _tutorialQuests[_tutorialQuests.Count - 1])
            {
                SendTutorialFinishAnalytic();
            }
        }

        // PORTED_RVA: 0x5f468b4
        private void OnTaskCompleted(string questId, string taskId)
        {
            if (_tutorialQuests.Contains(questId))
            {
                int step = CalcStepIndex(_manager, _tutorialQuests, questId, taskId);
                if (step > 0)
                {
                    SendTutorialProgressAnalytic(step);
                }
            }
        }

        // PORTED_RVA: 0x5f46808
        private void SendTutorialStartedAnalytic()
        {
            DTDAnalytics.Tutorial(_startCode);
        }

        // PORTED_RVA: 0x5f46950
        private void SendTutorialProgressAnalytic(int step)
        {
            DTDAnalytics.Tutorial(step);
        }

        // PORTED_RVA: 0x5f468a8
        private void SendTutorialFinishAnalytic()
        {
            DTDAnalytics.Tutorial(_finishCode);
        }
    }
}
