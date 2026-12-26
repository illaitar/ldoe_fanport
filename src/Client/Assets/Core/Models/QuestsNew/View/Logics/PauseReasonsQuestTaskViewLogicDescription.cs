// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.PauseReasonsQuestTaskViewLogicDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class PauseReasonsQuestTaskViewLogicDescription : IQuestTaskViewLogicDescription, ITyped
    {
        // PORTED_RVA: 0x5c7385c
        public List<IQuestTaskViewPauseReasonDescription> PauseReasons { get; } = new List<IQuestTaskViewPauseReasonDescription>();

        // PORTED_RVA: 0x5c73864
        public string Type { get; }

        // PORTED_RVA: 0x5c7386c
        public PauseReasonsQuestTaskViewLogicDescription(IDictionary<string, object> initNode)
        {
            Type = initNode.GetString("type", string.Empty);
            IDictionary<string, object> reasonsNode = initNode.TryGetNode("reasons");
            foreach (string key in reasonsNode.Keys)
            {
                IDictionary<string, object> reasonNode = reasonsNode.GetNode(key);
                string reasonType = reasonNode.GetString("type", string.Empty);
                PauseReasons.Add(FactoryManager.Factory.Build<IQuestTaskViewPauseReasonDescription>(reasonType, reasonNode));
            }
        }

        // PORTED_RVA: 0x5c6a290
        public IEither<Unit, IQuestTaskViewPauseReasonDescription> GetActiveReason(EntityContext context)
        {
            return PauseReasons
                .Where(reason => reason.Requirement.Check(context.Player, context.Arguments))
                .OrderBy(reason => reason.SortOrder)
                .FirstOrDefault()
                .AsOptional();
        }
    }
}
