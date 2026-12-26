// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.EvaQuestInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts
{
    public sealed class EvaQuestInfo : global::Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.EvaQuestContracts.IEvaQuestInfo
    {
        private readonly global::Assets.Core.Models.QuestsNew.QuestsCollection _collection;

        // PORTED_RVA: 0x4f963fc
        public string Id { get; }

        // PORTED_RVA: 0x4f96404
        public EvaQuestInfo(global::Assets.Core.Models.QuestsNew.QuestsCollection collection, string questId)
        {
            Id = questId;
            _collection = collection;
        }

        // PORTED_RVA: 0x4f95f2c
        public global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState GetQuestState()
        {
            if (!_collection.TryGetActiveQuest(Id, out global::Assets.Core.Models.QuestsNew.IQuest quest))
            {
                return global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Empty;
            }
            return quest.State;
        }

        // PORTED_RVA: 0x4f96448
        public int GetViewState(bool selfSelected)
        {
            if (selfSelected)
            {
                return 1;
            }
            if (!_collection.TryGetActiveQuest(Id, out global::Assets.Core.Models.QuestsNew.IQuest quest))
            {
                return 0;
            }
            global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState state = quest.State;
            if (state == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.Completed)
            {
                return 3;
            }
            return state == global::Assets.Core.Models.QuestsNew.Nodes.QuestNodeState.InProcess ? 2 : 0;
        }
    }
}
