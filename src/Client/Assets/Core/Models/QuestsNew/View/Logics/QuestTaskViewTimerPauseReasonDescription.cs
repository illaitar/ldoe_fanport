// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.QuestTaskViewTimerPauseReasonDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using Utils;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class QuestTaskViewTimerPauseReasonDescription : QuestTaskViewPauseReasonDescriptionBase
    {
        // PORTED_RVA: 0x5c75800
        private IAmount _tsAmount { get; }

        // PORTED_RVA: 0x5c75808
        public QuestTaskViewTimerPauseReasonDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            _tsAmount = FactoryManager.Factory.Build<IAmount>(initNode.GetValue("ts_amount", (object)0));
        }

        // PORTED_RVA: 0x5c75968
        protected override void OnActivate(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            container.TriggerTaskTimerPauseReasonVisibility(true);
            UpdateTimer(manager, args, container);
        }

        // PORTED_RVA: 0x5c75bc8
        protected override void OnUpdateView(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            UpdateTimer(manager, args, container);
        }

        // PORTED_RVA: 0x5c75a34
        private void UpdateTimer(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            float seconds = (float)_tsAmount.Generate(manager.Player, args);
            if (seconds <= 0f)
            {
                seconds = 0f;
            }
            container.SetPauseReasonTimerText(TextHelper.ParsTime(seconds));
        }
    }
}
