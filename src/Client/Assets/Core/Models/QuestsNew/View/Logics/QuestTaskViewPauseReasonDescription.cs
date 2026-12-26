// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.QuestTaskViewPauseReasonDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class QuestTaskViewPauseReasonDescription : QuestTaskViewPauseReasonDescriptionBase
    {
        // PORTED_RVA: 0x5c754d4
        public QuestTaskViewPauseReasonDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
        }

        // PORTED_RVA: 0x5c75720
        protected override void OnActivate(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
            container.TriggerTaskTimerPauseReasonVisibility(false);
        }

        // PORTED_RVA: 0x5c757c4
        protected override void OnUpdateView(GameManager manager, Arguments.Arguments args, IPauseReasonsQuestTaskViewLogicContainer container)
        {
        }
    }
}
