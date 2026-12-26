// PORTED_CLASS: Assets.Core.Models.QuestsNew.EmptyQuestModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew.Nodes;
using Extensions;

namespace Assets.Core.Models.QuestsNew
{
    public class EmptyQuestModel : QuestModel
    {
        // PORTED_RVA: 0x5c4dd4c
        public INode Behaviour => _behaviour;

        // PORTED_RVA: 0x5c4dd54
        public EmptyQuestModel(QuestDescription description, IEntityContext entityContext)
            : base(description, entityContext, EmptyRaw.Default, QuestNodeState.Ready, entityContext.Player.Context.AnalyticsManager)
        {
        }
    }
}
