// PORTED_CLASS: Assets.Core.Models.Producers.ProducerQuestDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.View;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;

namespace Assets.Core.Models.Producers
{
    public sealed class ProducerQuestDescription : IQuestViewDescription, IIdentified
    {
        private readonly int _sortOrder;

        // PORTED_RVA: 0x5c88c2c
        public string Id { get; }

        // PORTED_RVA: 0x5c88c34
        public QuestViewType ViewType { get; }

        // PORTED_RVA: 0x5c88c3c
        public string QuestName { get; }

        // PORTED_RVA: 0x5c88c44
        public string QuestDescriptionText { get; }

        // PORTED_RVA: 0x5c88c4c
        public string CompleteQuestNotifyDescription { get; }

        // PORTED_RVA: 0x5c88c54
        public bool HasDescription { get; }

        // PORTED_RVA: 0x5c88c5c
        public QuestViewDisplayOptions DisplayOptions { get; }

        // PORTED_RVA: 0x5c88c64
        public IReward RequiredEquipStacks { get; }

        // PORTED_RVA: 0x5c88c6c
        public IReward ActivateReward { get; }

        // PORTED_RVA: 0x5c88c74
        public IReward RestartReward { get; }

        // PORTED_RVA: 0x5c88c7c
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x5c88c84
        public IReward CancelReward { get; }

        // PORTED_RVA: 0x5c88c8c
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5c88c94
        public IReadOnlyList<ProducerQuestTaskDescription> Tasks { get; }

        // PORTED_RVA: 0x5c88c9c
        public ProducerQuestDescription(ProducerDescription graph)
        {
            Id = graph.Id;
            IDictionary<string, object> quest = graph.QuestBlock ?? EmptyRaw.Dictionary;

            string viewType = quest.GetString("view_type", string.Empty);
            ViewType = viewType == "main"
                ? QuestViewType.Main
                : viewType == "daily"
                    ? QuestViewType.Daily
                    : QuestViewType.Side;

            QuestName = quest.GetString("quest_name", string.Empty);
            QuestDescriptionText = quest.GetString("quest_description", string.Empty);
            CompleteQuestNotifyDescription = quest.GetString("complete_quest_notify_description", "complete_quest_notify_description");
            HasDescription = quest.GetBool("has_description", true);
            DisplayOptions =
                Option(quest, "show_on_global_map", true, QuestViewDisplayOptions.ShowOnGlobalMap) |
                Option(quest, "show_in_slot_machine", false, QuestViewDisplayOptions.ShowInSlotMachine) |
                Option(quest, "show_on_all_locations", true, QuestViewDisplayOptions.ShowOnAllLocations) |
                Option(quest, "show_notify", false, QuestViewDisplayOptions.ShowNotify) |
                Option(quest, "show_paused_tasks", true, QuestViewDisplayOptions.ShowPausedTasks);

            RequiredEquipStacks = Description.Description.BuildTypedDescription<IReward>(quest.TryGetNode("required_equip_stacks"));
            ActivateReward = Composite(quest, "activate_rewards");
            RestartReward = quest.ContainsKey("restart_rewards") ? Composite(quest, "restart_rewards") : ActivateReward;
            CompleteReward = Composite(quest, "complete_rewards");
            CancelReward = Composite(quest, "cancel_rewards");
            AnalyticsCategory = quest.GetString("analytics_category", string.Empty);
            _sortOrder = quest.GetInt("sort_order");

            List<ProducerQuestTaskDescription> tasks = new List<ProducerQuestTaskDescription>();
            foreach (IProducerTaskDescription task in graph.Tasks)
            {
                if (task is ObjectiveTaskDescription objective && !string.IsNullOrEmpty(objective.Objective))
                {
                    int target = objective.ResolveTarget(graph.Tasks);
                    tasks.Add(new ProducerQuestTaskDescription(objective, target, EmptyTaskTipDescription.Instance));
                }
            }
            Tasks = tasks;
        }

        // PORTED_RVA: 0x5c89850
        public int GetSortOrder() => _sortOrder;

        // PORTED_RVA: 0x5c89858
        public bool HasTask(string taskId)
        {
            foreach (ProducerQuestTaskDescription task in Tasks)
            {
                if (task.Objective.Objective == taskId)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5c8964c
        private static QuestViewDisplayOptions Option(IDictionary<string, object> quest, string key, bool defaultValue, QuestViewDisplayOptions option)
        {
            return quest.GetBool(key, defaultValue) ? option : QuestViewDisplayOptions.None;
        }

        // PORTED_RVA: 0x5c8966c
        private static IReward Composite(IDictionary<string, object> quest, string key)
        {
            Dictionary<string, object> node = new Dictionary<string, object>
            {
                ["type"] = "composite",
                ["rewards"] = quest.GetObjectList(key) ?? new List<object>(),
            };
            return Description.Description.BuildTypedDescription<IReward>(node);
        }
    }
}
