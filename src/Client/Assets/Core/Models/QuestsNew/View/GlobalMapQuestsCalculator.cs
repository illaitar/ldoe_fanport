// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.GlobalMapQuestsCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.QuestsNew.View
{
    public class GlobalMapQuestsCalculator : QuestsCalculatorBase
    {
        // PORTED_RVA: 0x5c6b534
        public override bool IsAppropriate(IQuestInfo questInfo, GameManager manager)
        {
            if (questInfo.QuestState != QuestNodeState.InProcess)
            {
                return false;
            }
            return (questInfo.Description.DisplayOptions & QuestViewDisplayOptions.ShowOnGlobalMap) != 0;
        }

        // PORTED_RVA: 0x5c6b6bc
        public GlobalMapQuestsCalculator()
        {
        }
    }
}
