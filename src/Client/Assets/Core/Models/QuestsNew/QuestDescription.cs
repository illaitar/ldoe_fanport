// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew.View;
using Extensions;

namespace Assets.Core.Models.QuestsNew
{
    public class QuestDescription : Description.Description, IComparable<QuestDescription>, IQuestViewDescription, IIdentified
    {
        private readonly bool _showOnGlobalMap;
        private readonly bool _showInSlotMachine;
        private readonly bool _showOnAllLocations;
        private readonly bool _showNotify;
        private readonly bool _showPausedTasks;
        private readonly int _sortOrder;

        // PORTED_RVA: 0x5c4f3e0
        public IDictionary<string, ITaskDescription> Tasks { get; } = new Dictionary<string, ITaskDescription>();

        // PORTED_RVA: 0x5c4f3e8
        public IDictionary<string, object> TasksOrder { get; }

        // PORTED_RVA: 0x5c4f3f0
        public IReward InitReward { get; }

        // PORTED_RVA: 0x5c4f3f8
        public IReward ActivateReward { get; }

        // PORTED_RVA: 0x5c4f400
        public IReward RestartReward { get; }

        // PORTED_RVA: 0x5c4f408
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x5c4f410
        public IReward CancelReward { get; }

        // PORTED_RVA: 0x5c4f418
        public IAmount ExpireTsAmount { get; }

        // PORTED_RVA: 0x5c4f420
        public bool IsExpiring { get; }

        // PORTED_RVA: 0x5c4f428
        public string QuestId { get; }

        // PORTED_RVA: 0x5c4f430
        public QuestViewType ViewType { get; }

        // PORTED_RVA: 0x5c4f438
        public string QuestName { get; }

        // PORTED_RVA: 0x5c4f440
        public string QuestDescriptionText { get; }

        // PORTED_RVA: 0x5c4f448
        public string CompleteQuestNotifyDescription { get; }

        // PORTED_RVA: 0x5c4f450
        public bool HasDescription { get; }

        // PORTED_RVA: 0x5c4f458
        public QuestViewDisplayOptions DisplayOptions { get; }

        // PORTED_RVA: 0x5c4f460
        public IReward RequiredEquipStacks { get; }

        // PORTED_RVA: 0x5c4f468
        public QuestDescription(string questId, IDictionary<string, object> descNode)
            : base(questId, descNode)
        {
            QuestId = questId;
            IDictionary<string, object> tasksNode = descNode.GetNode("tasks");
            foreach (string taskId in tasksNode.Keys)
            {
                IDictionary<string, object> taskNode = tasksNode.GetNode(taskId);
                string taskType = taskNode.GetString("type", "default");
                Tasks[taskId] = FactoryManager.Factory.Build<ITaskDescription>(taskType, questId, taskId, taskNode);
            }

            TasksOrder = RawNodeDetacher.DetachRawNode(descNode.GetNode("tasks_order"));
            IDictionary<string, object> completeRewardNode = descNode.TryGetNode("complete_reward");
            CompleteReward = FactoryManager.Factory.Build<IReward>(completeRewardNode.GetString("type", string.Empty), completeRewardNode);
            IDictionary<string, object> activateRewardNode = descNode.TryGetNode("activate_reward");
            ActivateReward = FactoryManager.Factory.Build<IReward>(activateRewardNode.GetString("type", string.Empty), activateRewardNode);
            IDictionary<string, object> restartRewardNode = descNode.TryGetNode("restart_reward");
            RestartReward = FactoryManager.Factory.Build<IReward>(restartRewardNode.GetString("type", string.Empty), restartRewardNode);
            IDictionary<string, object> initRewardNode = descNode.TryGetNode("init_reward");
            InitReward = FactoryManager.Factory.Build<IReward>(initRewardNode.GetString("type", string.Empty), initRewardNode);
            IDictionary<string, object> cancelRewardNode = descNode.TryGetNode("cancel_reward");
            CancelReward = FactoryManager.Factory.Build<IReward>(cancelRewardNode.GetString("type", string.Empty), cancelRewardNode);
            IsExpiring = descNode.GetBool("is_expiring", false);
            ExpireTsAmount = FactoryManager.Factory.Build<IAmount>(descNode.GetValue("expire_ts_amount", (object)0));
            ViewType = GetViewType(descNode.GetString("view_type", string.Empty));
            QuestName = descNode.GetString("quest_name", string.Empty);
            QuestDescriptionText = descNode.GetString("quest_description", string.Empty);
            CompleteQuestNotifyDescription = descNode.GetString("complete_quest_notify_description", "complete_quest_notify_description");
            HasDescription = descNode.GetBool("has_description", true);
            RequiredEquipStacks = BuildTypedDescription<IReward>(descNode.TryGetNode("required_equip_stacks"));

            _showOnGlobalMap = descNode.GetBool("show_on_global_map", true);
            _showInSlotMachine = descNode.GetBool("show_in_slot_machine", false);
            _showOnAllLocations = descNode.GetBool("show_on_all_locations", true);
            _showNotify = descNode.GetBool("show_notify", false);
            _showPausedTasks = descNode.GetBool("show_paused_tasks", true);

            if (_showOnGlobalMap) DisplayOptions |= QuestViewDisplayOptions.ShowOnGlobalMap;
            if (_showInSlotMachine) DisplayOptions |= QuestViewDisplayOptions.ShowInSlotMachine;
            if (_showOnAllLocations) DisplayOptions |= QuestViewDisplayOptions.ShowOnAllLocations;
            if (_showNotify) DisplayOptions |= QuestViewDisplayOptions.ShowNotify;
            if (_showPausedTasks) DisplayOptions |= QuestViewDisplayOptions.ShowPausedTasks;

            _sortOrder = descNode.GetInt("sort_order", 0);
        }

        // PORTED_RVA: 0x5c503f8
        private QuestViewType GetViewType(string typeId)
        {
            if (typeId == "main")
            {
                return QuestViewType.Main;
            }
            if (typeId == "daily")
            {
                return QuestViewType.Daily;
            }
            return QuestViewType.Side;
        }

        // PORTED_RVA: 0x5c50484
        public int GetSortOrder()
        {
            return _sortOrder;
        }

        // PORTED_RVA: 0x5c5048c
        public int CompareTo(QuestDescription other)
        {
            return QuestViewOrder.Compare(this, other);
        }
    }
}
