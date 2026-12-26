// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.QuestTaskViewPauseReasonDescriptionBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public abstract class QuestTaskViewPauseReasonDescriptionBase : IQuestTaskViewPauseReasonDescription, ITyped
    {
        // PORTED_RVA: 0x5c757c8
        public string Type { get; }

        // PORTED_RVA: 0x5c757d0
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5c757d8
        public string Description { get; }

        // PORTED_RVA: 0x5c757e0
        public int SortOrder { get; }

        // PORTED_RVA: 0x5c754d8
        protected QuestTaskViewPauseReasonDescriptionBase(IDictionary<string, object> initNode)
        {
            IDictionary<string, object> requirementNode = initNode.TryGetNode("requirement", Consts.EmptyNode);
            string requirementType = requirementNode.GetString("type", string.Empty);
            Requirement = FactoryManager.Factory.Build<IRequirement>(requirementType, requirementNode);
            Description = initNode.GetString("description", string.Empty);
            SortOrder = initNode.GetInt("sort_order", 0);
            Type = initNode.GetString("type", string.Empty);
        }

        // PORTED_RVA: 0x5c757e8
        public void Activate(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            OnActivate(manager, args, container);
        }

        // PORTED_RVA: 0x5c757f4
        public void UpdateView(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            OnUpdateView(manager, args, container);
        }

        protected abstract void OnActivate(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container);
        protected abstract void OnUpdateView(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container);
    }
}
