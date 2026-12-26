// PORTED_CLASS: Assets.Core.Models.QuestsNew.QuestCatalog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Producers;
using Assets.Core.Models.QuestsNew.Nodes;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;

namespace Assets.Core.Models.QuestsNew
{
    public sealed class QuestCatalog
    {
        private readonly Descriptions<QuestDescription> _quests;
        private readonly Dictionary<string, ProducerQuestDescription> _producerQuests = new Dictionary<string, ProducerQuestDescription>();

        // PORTED_RVA: 0x5c4e73c
        public QuestCatalog(Descriptions<QuestDescription> quests, IReadOnlyList<ProducerDescription> questGraphs = null, bool preferQuestGraphs = false)
        {
            _quests = quests;
            if (questGraphs == null)
            {
                return;
            }

            foreach (ProducerDescription graph in questGraphs)
            {
                if (!_quests.ContainsKey(graph.Id) || preferQuestGraphs)
                {
                    _producerQuests[graph.Id] = new ProducerQuestDescription(graph);
                }
            }
        }

        // PORTED_RVA: 0x5c4eba0
        public bool IsProducerQuest(string questId)
        {
            return questId != null && _producerQuests.ContainsKey(questId);
        }

        // PORTED_RVA: 0x5c4ec0c
        public bool Contains(string questId)
        {
            return _quests.ContainsKey(questId);
        }

        // PORTED_RVA: 0x5c4eca0
        public bool ContainsTask(string questId, string taskId)
        {
            if (_producerQuests.TryGetValue(questId, out ProducerQuestDescription producerQuest))
            {
                return producerQuest.HasTask(taskId);
            }

            if (_quests.TryGetValue(questId, out QuestDescription quest))
            {
                return quest.Tasks.ContainsKey(taskId);
            }

            return false;
        }

        // PORTED_RVA: 0x5c4edf8
        public bool TryGetAnalyticsCategory(string questId, out string category)
        {
            category = _producerQuests.TryGetValue(questId, out ProducerQuestDescription producerQuest)
                ? producerQuest.AnalyticsCategory
                : null;
            return !string.IsNullOrEmpty(category);
        }

        // PORTED_RVA: 0x5c4eea0
        public IQuest Create(string questId, IDictionary<string, object> saveNode, QuestNodeState state, IEntityContext entityContext)
        {
            LdoeClient.Utils.IAnalyticsManager analytics = entityContext.Player.Context.AnalyticsManager;
            if (_producerQuests.TryGetValue(questId, out ProducerQuestDescription producerQuest))
            {
                return new ProducerQuest(producerQuest, entityContext, saveNode, state, analytics);
            }

            return new QuestModel(_quests[questId], entityContext, saveNode, state, analytics);
        }

        // PORTED_RVA: 0x5c4f058
        public IQuest CreateInactive(string questId, IEntityContext entityContext)
        {
            if (_producerQuests.TryGetValue(questId, out ProducerQuestDescription producerQuest))
            {
                return new ProducerQuest(producerQuest, entityContext, EmptyRaw.Default, QuestNodeState.Ready, entityContext.Player.Context.AnalyticsManager);
            }

            return new EmptyQuestModel(_quests[questId], entityContext);
        }

        // PORTED_RVA: 0x5c4f25c
        public IQuestInfo CreateInactiveInfo(string questId)
        {
            if (_producerQuests.TryGetValue(questId, out ProducerQuestDescription producerQuest))
            {
                return new EmptyQuestInfo(questId, producerQuest, producerQuest.Tasks);
            }

            QuestDescription quest = _quests[questId];
            return new EmptyQuestInfo(questId, quest, quest.Tasks.Values);
        }
    }
}
